using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Keywords;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>The first Amount cards with Stay on Field the owner plays each turn each add a 0-cost copy of themselves to the hand.</summary>
[CustomID("PARRAIN-CARD_COLLECTION_POWER")]
public class CardCollectionPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(ParrainProjKeywords.StayOnField)];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;
        if (card.Owner != Owner.Player || !IsStayOnField(card))
            return;

        // Counted from the play history (like Ambush), so plays made before this power was applied still count
        // toward "the first X this turn". This play has already started, so it is included.
        int position = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == Owner.Player && IsStayOnField(e.CardPlay.Card)
                && e.HappenedThisTurn(CombatState));
        if (position > Amount)
            return;

        Flash();
        // Vanilla DualWield clone; the 0 cost lasts the rest of the combat (like Signature Weapon).
        CardModel copy = card.CreateClone();
        copy.EnergyCost.SetThisCombat(0, reduceOnly: true);
        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner.Player);
    }

    private static bool IsStayOnField(CardModel card) => card.Keywords.Contains(ParrainProjKeywords.StayOnField);
}
