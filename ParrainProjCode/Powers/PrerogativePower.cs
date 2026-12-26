using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = number of Prerogatives played; the first Amount cards the owner plays each turn cost CostIncrease more.
/// Cards = the extra cards drawn at the start of the owner's turn, summed over every copy played (2, or 3 upgraded),
/// which the card adds through <see cref="AddDraw"/> after applying a stack.
/// </summary>
[CustomID("PARRAIN-PREROGATIVE_POWER")]
public class PrerogativePower : ParrainProjPower
{
    private const int CostIncrease = 1;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Vanilla ThieveryPower / MonologuePower: a power-side var that grows at runtime and is shown in the text.
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(0)];

    public void AddDraw(int cards)
    {
        DynamicVars.Cards.BaseValue += cards;
        InvokeDisplayAmountChanged();
    }

    // Vanilla ClarityPower.
    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner.Player)
            return count;
        return count + DynamicVars.Cards.IntValue;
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
