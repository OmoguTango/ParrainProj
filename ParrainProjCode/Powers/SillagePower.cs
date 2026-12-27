using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using ParrainProj.ParrainProjCode.Nodes;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Value-tracking counter power; the bar visual itself lives in NSillageBar.</summary>
[CustomID("PARRAIN-SILLAGE_POWER")]
public class SillagePower : ParrainProjPower
{
    public const int MinValue = 1;
    public const int MaxValue = 6;

    /// <summary>
    /// Sillage loses this much at the start of each of the owner's turns (never below MinValue). The decay skips the
    /// Showtime/Adage lock but still counts as a change for ISillageListener.
    /// </summary>
    public const int TurnStartDecay = 1;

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
    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == Owner && !wasRemovalPrevented)
            WithBar(bar => bar.FadeOut());
        return base.AfterDeath(choiceContext, creature, source, wasRemovalPrevented, deathAnimLength);
    }

    private void PushValueToBar() => WithBar(bar => bar.SetValue(Amount));

    // The bar sits on the local player's combat UI, so only the local player's own Sillage may drive it.
    // In multiplayer a teammate's SillagePower would otherwise write to (or fade) this screen's bar.
    private void WithBar(Action<NSillageBar> action)
    {
        if (!LocalContext.IsMe(Owner)) return;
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
    /// Anything below MinValue (including negatives) becomes MinValue. An existing power is set absolutely via
    /// PowerModel.SetAmount; on a decrease a zero-delta PowerCmd.Apply fires first to trigger the normal
    /// "power applied" hooks/flash.
    /// </summary>
    public static async Task SetValue(PlayerChoiceContext choiceContext, Creature owner, CardModel source, int targetValue)
    {
        targetValue = Math.Clamp(targetValue, MinValue, MaxValue);
        if (GetValue(owner) == targetValue) return;

        // Showtime and Adage lock the value: the change is dropped (no listeners fire).
        ShowtimePower? showtime = owner.GetPower<ShowtimePower>();
        AdagePower? adage = owner.GetPower<AdagePower>();
        if (showtime != null || adage != null)
        {
            if (showtime != null)
                await showtime.OnSillageChangeBlocked();
            if (adage != null)
                await adage.OnSillageChangeBlocked();
            return;
        }

        await ApplyValue(choiceContext, owner, source, targetValue);
    }

    // BeforeSideTurnStart runs before every player's turn setup, so this always lands before AfterEnergyReset effects
    // that read Sillage (CarnivalPower). There is no source card, hence the null.
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
            await ApplyValue(choiceContext, Owner, null, Math.Max(MinValue, Amount - TurnStartDecay));
    }

    /// <summary>Writes an already-clamped value with no lock check, then notifies listeners of a real change.</summary>
    private static async Task ApplyValue(PlayerChoiceContext choiceContext, Creature owner, CardModel? source, int targetValue)
    {
        int oldValue = GetValue(owner);
        if (oldValue == targetValue) return;

        SillagePower? power = owner.GetPower<SillagePower>();
        if (power == null)
        {
            await PowerCmd.Apply<SillagePower>(choiceContext, owner, targetValue, owner, source, false);
        }
        else
        {
            if (targetValue < power.Amount)
                await PowerCmd.Apply<SillagePower>(choiceContext, owner, 0M, owner, source, false);
            power.SetAmount(targetValue);
        }

        int newValue = GetValue(owner);
        if (newValue == oldValue) return;
        foreach (ISillageListener listener in owner.Powers.OfType<ISillageListener>().ToList())
            await listener.AfterSillageChanged(choiceContext, oldValue, newValue);
    }
}
