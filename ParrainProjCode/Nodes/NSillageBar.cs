using System.Runtime.CompilerServices;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ParrainProj.ParrainProjCode.Extensions;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Nodes;

/// <summary>
/// Persistent visual for SillagePower — a vertical fill bar via a TextureProgressBar child.
/// Deliberately not a custom Node subclass, to avoid a MonoMod JIT-hook reentrancy crash on new script types (see project memory).
/// </summary>
public sealed class NSillageBar
{
    private const string TrackImage = "sillage_track.png";
    private const string FillImage = "sillage_fill.png";
    private const double FillTweenDuration = 0.25;
    private static readonly Vector2 FallbackBarSize = new(10, 80);

    public Node2D Container { get; }
    private readonly TextureProgressBar _bar;
    private Tween? _fillTween;
    private Tween? _fadeTween;

    private NSillageBar(Node2D container, TextureProgressBar bar)
    {
        Container = container;
        _bar = bar;
    }

    // One NSillageBar per NCombatUi, created lazily and scoped to the battle room's lifetime.
    private static readonly AddedNode<NCombatUi, Node2D> _addedNode = new(CreateContainer);
    private static readonly ConditionalWeakTable<NCombatUi, NSillageBar> _states = new();

    /// <summary>Call once during mod init to register the attach-point patch.</summary>
    public static void Register() => _ = _addedNode;

    public static NSillageBar For(NCombatUi ui)
    {
        _ = _addedNode.Get(ui); // ensures the container is created and attached
        _states.TryGetValue(ui, out NSillageBar? state);
        return state!;
    }

    private static Node2D CreateContainer(NCombatUi ui)
    {
        NSillageBar state = Create(0);
        _states.Add(ui, state);
        return state.Container;
    }

    private static NSillageBar Create(int initialValue)
    {
        var container = new Node2D();
        var bar = new TextureProgressBar
        {
            // MinValue is 0 (not SillagePower.MinValue) so the fill fraction is Value / MaxValue.
            MinValue = 0,
            MaxValue = SillagePower.MaxValue,
            Value = initialValue,
            FillMode = (int)TextureProgressBar.FillModeEnum.BottomToTop,
            TextureUnder = LoadTexture(TrackImage),
            TextureProgress = LoadTexture(FillImage)
        };
        bar.Size = bar.TextureUnder?.GetSize() ?? FallbackBarSize;
        container.AddChild(bar);

        container.ZIndex = -1; // behind cards
        container.Position = new Vector2(240, 500); // hardcoded, tuned by eye
        container.Scale = new Vector2(2, 3);

        return new NSillageBar(container, bar);
    }

    private static Texture2D? LoadTexture(string fileName)
    {
        string path = fileName.SillageImagePath();
        if (ResourceLoader.Exists(path))
            return GD.Load<Texture2D>(path);

        MainFile.Logger.Info("Could not find Sillage bar image: " + path);
        return null;
    }

    /// <summary>Animates the bar to the given value.</summary>
    public void SetValue(int value)
    {
        _fillTween?.Kill();
        _fillTween = _bar.CreateTween();
        _fillTween.TweenProperty(_bar, "value", value, FillTweenDuration)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
    }

    /// <summary>Fades the whole bar out (mirrors NCreature.AnimDisableUi's HP-bar-fade recipe).</summary>
    public void FadeOut()
    {
        _fadeTween?.Kill();
        _fadeTween = Container.CreateTween();
        _fadeTween.TweenProperty(Container, "modulate:a", 0f, 0.5)
            .SetDelay(0.5).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Expo);
    }
}
