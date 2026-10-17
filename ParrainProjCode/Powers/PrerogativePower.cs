using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = number of Prerogatives played. Draw DrawPerStack x Amount extra cards at the start of the owner's turn;
/// the first Amount cards they play each turn cost CostIncrease more.
/// </summary>
public class PrerogativePower : ParrainProjPower
{
    private const int DrawPerStack = 2;
    private const int CostIncrease = 1;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Vanilla ClarityPower.
    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner.Player)
            return count;
        return count + DrawPerStack * Amount;
    }

    // Vanilla BorrowedTimePower / CuriousPower.
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        // Skip X-cost and unplayable (negative cost) cards.
        if (card.Owner.Creature != Owner || card.EnergyCost.CostsX || originalCost < 0m)
            return false;

        // Same count vanilla Pinpoint/Stomp use; the card being played isn't finished yet, so it isn't counted.
        int played = CombatManager.Instance.History.CardPlaysFinished
            .Count(e => e.CardPlay.Card.Owner == Owner.Player && e.HappenedThisTurn(CombatState));
        if (played >= Amount)
            return false;

        modifiedCost = originalCost + CostIncrease;
        return true;
    }
}
