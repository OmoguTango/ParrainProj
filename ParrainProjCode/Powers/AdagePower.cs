using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = turns left. While present, the owner's Sillage can't change (no reward, unlike Showtime).
/// Loses 1 at the end of each of the owner's turns, so Amount 2 covers the turn it was applied and the next one.
/// </summary>
[CustomID("PARRAIN-ADAGE_POWER")]
public class AdagePower : ParrainProjPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Called by SillagePower.SetValue in place of the change it blocked.</summary>
    public Task OnSillageChangeBlocked()
    {
        Flash();
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Decrement(this);
    }
}
