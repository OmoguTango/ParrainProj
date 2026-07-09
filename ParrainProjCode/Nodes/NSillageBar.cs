using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ParrainProj.ParrainProjCode.Extensions;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Nodes;

/// <summary>
/// Persistent visual for SillagePower — a vertical fill bar via a TextureProgressBar child.
/// </summary>
public partial class NSillageBar : Node2D
{
    private const string TrackImage = "sillage_track.png";
    private const string FillImage = "sillage_fill.png";

    private const double FillTweenDuration = 0.25;

    private TextureProgressBar _bar = null!;
    private Tween? _fillTween;

    // One NSillageBar per NCombatUi, created lazily and scoped to the battle room's lifetime.
    private static readonly AddedNode<NCombatUi, NSillageBar> _addedNode =
        new(_ => Create(0));

    /// <summary>Call once during mod init to register the attach-point patch.</summary>
    public static void Register() => _ = _addedNode;

    /// <summary>Call once during mod init, before combat, to avoid a JIT-hook reentrancy crash on first use.</summary>
    public static void WarmUpJit()
    {
        var probe = new NSillageBar();
        probe.AddChild(new Node());
        probe.Free();
    }

    public static NSillageBar For(NCombatUi ui) => _addedNode.Get(ui);

    public static NSillageBar Create(int initialValue)
    {
        var bar = new NSillageBar();
        bar.BuildChildren(initialValue);
        return bar;
    }

    private static readonly Vector2 FallbackBarSize = new(10, 80);

    private void BuildChildren(int initialValue)
    {
        _bar = new TextureProgressBar
        {
            // MinValue is 0 (not SillagePower.MinValue) so the fill fraction is Value / MaxValue.
            MinValue = 0,
            MaxValue = SillagePower.MaxValue,
            Value = initialValue,
            FillMode = (int)TextureProgressBar.FillModeEnum.BottomToTop,
            TextureUnder = LoadTexture(TrackImage),
            TextureProgress = LoadTexture(FillImage)
        };
        _bar.Size = _bar.TextureUnder?.GetSize() ?? FallbackBarSize;
        AddChild(_bar);

        ZIndex = -1; // behind cards
        Position = new Vector2(240, 500); // hardcoded, tuned by eye
        Scale = new Vector2(2, 3);
    }

    private static Texture2D? LoadTexture(string fileName)
    {
        string path = fileName.SillageImagePath();
        if (ResourceLoader.Exists(path))
            return GD.Load<Texture2D>(path);

        MainFile.Logger.Info("Could not find Sillage bar image: " + path);
        return null;
    }

    /// <summary>Animates the bar to the given value. Must stay synchronous (no CallDeferred) — see JIT-hook reentrancy note in project memory.</summary>
    public void SetValue(int value)
    {
        _fillTween?.Kill();
        _fillTween = CreateTween();
        _fillTween.TweenProperty(_bar, "value", value, FillTweenDuration)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
    }
}
