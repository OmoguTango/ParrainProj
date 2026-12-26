using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// At the end of the owner's turn, if they played fewer than PlayLimit cards this turn,
/// they draw Amount additional cards at the start of the next turn.
/// </summary>
[CustomID("PARRAIN-PACIFIC_POWER")]
public class PacificPower : ParrainProjPower
{
    private const int PlayLimit = 5;

    private bool _drawNextTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Set at every turn end, so it holds for exactly the next turn start.
    private bool DrawNextTurn
    {
        get => _drawNextTurn;
        set
        {
            AssertMutable();
            _drawNextTurn = value;
        }
    }

    public override Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;

        // Same count vanilla Pinpoint/Stomp use for "cards played this turn".
        int played = CombatManager.Instance.History.CardPlaysFinished
            .Count(e => e.CardPlay.Card.Owner == Owner.Player && e.HappenedThisTurn(CombatState));
        DrawNextTurn = played < PlayLimit;
        return Task.CompletedTask;
    }

    // Vanilla ClarityPower, same as PrerogativePower.
    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner.Player || !DrawNextTurn)
            return count;
        return count + Amount;
    }

    public override Task AfterEnergyReset(Player player)
    {
        if (player == Owner.Player && DrawNextTurn)
            Flash();
        return Task.CompletedTask;
    }
}
