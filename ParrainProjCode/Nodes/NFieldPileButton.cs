using System.Runtime.CompilerServices;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using ParrainProj.ParrainProjCode.Extensions;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Nodes;

/// <summary>
/// A pile button for the Field, sitting above vanilla's exhaust button. Clicking it opens vanilla's
/// <see cref="NCardPileScreen"/> on the local player's Field, the same screen the exhaust button opens, so the cards are
/// readable at full size. Mirrors <see cref="NCombatCardPile"/>'s behaviour (count, hover tip, empty-pile thought bubble,
/// click again to close) but is built from plain Godot nodes: deliberately not a custom Node subclass, to avoid the
/// MonoMod JIT-hook crash on new script types (see CLAUDE.md).
/// </summary>
public sealed class NFieldPileButton
{
    private const string IconImage = "field_pile.png";
    private const string LocTable = "static_hover_tips";
    private const string LocKey = "PARRAIN-FIELD_PILE";
    private static readonly Vector2 IconSize = new(80, 80);
    // Distance above the exhaust button's shown position. Tuned by eye.
    private static readonly Vector2 OffsetFromExhaust = new(0, -110);
    private static readonly Vector2 HoverScale = Vector2.One * 1.25f;
    // Where vanilla puts the exhaust pile's hover tip relative to its button (NCombatCardPile.OnFocus).
    private static readonly Vector2 HoverTipOffset = new(-320f, -125f);

    private readonly Control _root;
    private readonly Control _icon;
    private readonly MegaLabel? _count;
    private NCombatUi? _ui;
    private Player? _player;
    private CardPile? _pile;
    private Tween? _bumpTween;

    // One button per NCombatUi, created when the UI is ready, hidden until Initialize gives it the local player.
    private static readonly AddedNode<NCombatUi, Control> _addedNode = new(CreateRoot);
    private static readonly ConditionalWeakTable<NCombatUi, NFieldPileButton> _states = new();

    /// <summary>Call once during mod init to register the attach-point patch.</summary>
    public static void Register() => _ = _addedNode;

    public static NFieldPileButton For(NCombatUi ui)
    {
        _ = _addedNode.Get(ui);
        _states.TryGetValue(ui, out NFieldPileButton? state);
        return state!;
    }

    private static Control CreateRoot(NCombatUi ui)
    {
        var button = new NFieldPileButton(ui);
        _states.Add(ui, button);
        return button._root;
    }

    private NFieldPileButton(NCombatUi ui)
    {
        NExhaustPileButton exhaust = ui.ExhaustPile;
        // Same size as the exhaust button, so the duplicated vanilla icon and count badge keep their layout.
        Vector2 size = exhaust.Size != Vector2.Zero ? exhaust.Size : IconSize;
        _root = new Control
        {
            Name = "ParrainFieldPileButton",
            Size = size,
            PivotOffset = size / 2f,
            MouseFilter = Control.MouseFilterEnum.Stop,
            Visible = false
        };

        _icon = CreateIcon(exhaust, size);
        _icon.MouseFilter = Control.MouseFilterEnum.Ignore;
        _root.AddChild(_icon);

        // Reuse vanilla's count badge so the number matches the other pile buttons' font and backing.
        if (exhaust.GetNodeOrNull<Control>("CountContainer")?.Duplicate() is Control countContainer)
        {
            countContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
            _root.AddChild(countContainer);
            _count = countContainer.GetNodeOrNull<MegaLabel>("Count");
        }

        _root.MouseEntered += OnHover;
        _root.MouseExited += OnUnhover;
        _root.GuiInput += OnGuiInput;
    }

    // field_pile.png when it exists; until then a copy of the exhaust button's own icon as the placeholder.
    private static Control CreateIcon(NExhaustPileButton exhaust, Vector2 buttonSize)
    {
        string path = IconImage.CharacterUiPath();
        if (!ResourceLoader.Exists(path) && exhaust.GetNodeOrNull<Control>("Icon")?.Duplicate() is Control vanillaIcon)
        {
            MainFile.Logger.Info("Could not find Field pile icon, using the exhaust pile icon: " + path);
            return vanillaIcon;
        }

        return new TextureRect
        {
            Texture = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Size = IconSize,
            Position = (buttonSize - IconSize) / 2f,
            PivotOffset = IconSize / 2f
        };
    }

    /// <summary>Binds the button to the local player's Field and shows it. Called from NCombatUi.Activate.</summary>
    public void Initialize(NCombatUi ui, Player player)
    {
        _ui = ui;
        _player = player;
        _pile = FieldPile.FieldType.GetPile(player);
        _pile.ContentsChanged += RefreshCount;
        _root.TreeExiting += () =>
        {
            if (_pile != null) _pile.ContentsChanged -= RefreshCount;
        };
        Window window = _root.GetTree().Root;
        window.SizeChanged += Reposition;
        _root.TreeExiting += () => window.SizeChanged -= Reposition;

        RefreshCount();
        Reposition();
        _root.Visible = true;
    }

    // Same formula vanilla uses for the exhaust button's shown position (NExhaustPileButton._Ready and
    // SetAnimInOutPositions), so this stays above it whether or not the exhaust button is currently showing.
    private void Reposition()
    {
        if (_ui == null || NGame.Instance == null) return;
        NExhaustPileButton exhaust = _ui.ExhaustPile;
        Vector2 exhaustShown = NGame.Instance.Size - new Vector2(exhaust.OffsetRight + 100f, -exhaust.OffsetBottom + 90f);
        Transform2D parentTransform = exhaust.GetParent<Control>().GetGlobalTransform();
        _root.GlobalPosition = parentTransform * exhaustShown + OffsetFromExhaust;
    }

    private void RefreshCount() => _count?.SetTextAutoSize((_pile?.Cards.Count ?? 0).ToString());

    private void OnHover()
    {
        var tip = new HoverTip(new LocString(LocTable, LocKey + ".title"), new LocString(LocTable, LocKey + ".description"));
        NHoverTipSet? tipSet = NHoverTipSet.CreateAndShow(_root, tip);
        if (tipSet != null)
            tipSet.GlobalPosition = _root.GlobalPosition + HoverTipOffset;
        Bump(HoverScale, 0.05);
    }

    private void OnUnhover()
    {
        NHoverTipSet.Remove(_root);
        Bump(Vector2.One, 0.5);
    }

    private void Bump(Vector2 scale, double duration)
    {
        _bumpTween?.Kill();
        _bumpTween = _icon.CreateTween();
        _bumpTween.TweenProperty(_icon, "scale", scale, duration)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Expo);
    }

    private void OnGuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false })
        {
            _root.AcceptEvent();
            OnRelease();
        }
    }

    // Mirrors NCombatCardPile.OnRelease.
    private void OnRelease()
    {
        if (_pile == null || _player == null || !CombatManager.Instance.IsInProgress) return;

        if (NTargetManager.Instance.IsInSelection)
            NTargetManager.Instance.CancelTargeting();

        NCapstoneContainer? capstone = NCapstoneContainer.Instance;
        if (_pile.IsEmpty)
        {
            if (capstone != null && capstone.InUse)
                capstone.Close();
            string message = new LocString(LocTable, LocKey + ".empty").GetFormattedText();
            NThoughtBubbleVfx? bubble = NThoughtBubbleVfx.Create(message, _player.Creature, 2.0);
            if (bubble != null)
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(bubble);
        }
        else if (capstone?.CurrentCapstoneScreen is NCardPileScreen screen && screen.Pile == _pile)
        {
            capstone.Close();
        }
        else
        {
            NCardPileScreen.ShowScreen(_pile, Array.Empty<string>());
        }
    }
}
