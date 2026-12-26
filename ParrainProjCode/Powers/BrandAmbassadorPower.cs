using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// The next Amount cards the owner plays cost 0. Vanilla FreeSkillPower for any card type: Late cost hook for cards
/// in Hand/Play, one stack used per play in BeforeCardPlayed, kept across turns until used.
/// </summary>
[CustomID("PARRAIN-BRAND_AMBASSADOR_POWER")]
public class BrandAmbassadorPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != Owner || !InHandOrPlay(card))
            return false;

        modifiedCost = 0m;
        return true;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner && InHandOrPlay(cardPlay.Card))
            await PowerCmd.Decrement(this);
    }

    private static bool InHandOrPlay(CardModel card) => card.Pile?.Type is PileType.Hand or PileType.Play;
}
