using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using ParrainProj.ParrainProjCode.Nodes;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Value-tracking counter power; the bar visual itself lives in NSillageBar.</summary>
public class SillagePower : ParrainProjPower
{
    public const int MinValue = 1;
    public const int MaxValue = 6;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        DisplayAmountChanged += PushValueToBar;
        PushValueToBar();
        return base.AfterApplied(applier, cardSource);
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        DisplayAmountChanged -= PushValueToBar;
        return base.AfterRemoved(oldOwner);
    }

    private void PushValueToBar()
    {
        NCombatUi? ui = NCombatRoom.Instance?.Ui;
        if (ui != null)
            NSillageBar.For(ui).SetValue(Amount);
    }

    public static int GetValue(Creature owner)
        => owner.GetPower<SillagePower>()?.Amount ?? 0;

    public static bool IsInRange(Creature owner, int min, int max)
    {
        int v = GetValue(owner);
        return v >= min && v <= max;
    }

    /// <summary>Clamps to [MinValue, MaxValue] and applies the delta; cards should call this instead of CommonActions.Apply directly.</summary>
    public static async Task SetValue(Creature owner, CardModel? source, int targetValue)
    {
        targetValue = Math.Clamp(targetValue, MinValue, MaxValue);
        int current = GetValue(owner);
        int delta = targetValue - current;
        if (delta == 0) return;
        await CommonActions.Apply<SillagePower>(owner, source, (decimal)delta, false);
    }
}
