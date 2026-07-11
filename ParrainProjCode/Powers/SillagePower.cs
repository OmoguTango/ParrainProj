using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using ParrainProj.ParrainProjCode.Nodes;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Value-tracking counter power; the bar visual itself lives in NSillageBar.</summary>
public class SillagePower : ParrainProjPower
{
    public const int MinValue = 0;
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

    // Fires before RemoveAllPowersAfterDeath, so Owner is still valid here.
    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == Owner && !wasRemovalPrevented)
            WithBar(bar => bar.FadeOut());
        return base.AfterDeath(choiceContext, creature, wasRemovalPrevented, deathAnimLength);
    }

    private void PushValueToBar() => WithBar(bar => bar.SetValue(Amount));

    private static void WithBar(Action<NSillageBar> action)
    {
        NCombatUi? ui = NCombatRoom.Instance?.Ui;
        if (ui != null)
            action(NSillageBar.For(ui));
    }

    public static int GetValue(Creature owner)
        => owner.GetPower<SillagePower>()?.Amount ?? 0;

    public static bool IsInRange(Creature owner, int min, int max)
    {
        int v = GetValue(owner);
        return v >= min && v <= max;
    }

    /// <summary>
    /// Clamps to [MinValue, MaxValue] and sets the value; cards should call this instead of PowerCmd.Apply directly.
    /// Uses PowerModel.SetAmount to bypass the non-overridable removal-at-zero check, so the power persists at 0
    /// instead of being removed. A throwaway nonzero PowerCmd.Apply still fires first (before any SetAmount call)
    /// to trigger normal "power applied" hooks/flash.
    /// </summary>
    public static async Task SetValue(PlayerChoiceContext choiceContext, Creature owner, CardModel source, int targetValue)
    {
        targetValue = Math.Clamp(targetValue, MinValue, MaxValue);
        SillagePower? power = owner.GetPower<SillagePower>();
        if (power == null)
        {
            if (targetValue <= 0)
            {
                SillagePower? created = await PowerCmd.Apply<SillagePower>(choiceContext, owner, 1M, owner, source, false);
                created?.SetAmount(Math.Max(targetValue, 0));
                return;
            }
            await PowerCmd.Apply<SillagePower>(choiceContext, owner, targetValue, owner, source, false);
            return;
        }
        if (power.Amount == targetValue) return;
        if (targetValue < power.Amount)
            await PowerCmd.Apply<SillagePower>(choiceContext, owner, 0M, owner, source, false);
        power.SetAmount(targetValue);
    }
}
