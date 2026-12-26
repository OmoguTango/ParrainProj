using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>The first time the owner plays an Attack during their turn, add Amount Débordements to their hand.</summary>
[CustomID("PARRAIN-SECOND_INTENTION_POWER")]
public class SecondIntentionPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Whether the added Débordements are upgraded; see <see cref="SecondIntentionPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Debordement>(AddsUpgradedCards)];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // "During your turn" check as vanilla Tingsha/ChainsOfBindingPower.
        if (cardPlay.Card.Owner != Owner.Player || cardPlay.Card.Type != CardType.Attack || CombatState.CurrentSide != Owner.Side)
            return;

        // The play is recorded in CardPlaysStarted before OnPlay, so the first Attack this turn sees a count of 1
        // (vanilla JugglingPower counts the same list). Attacks played before this power was applied still count.
        int attacksThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == Owner.Player && e.CardPlay.Card.Type == CardType.Attack
                && e.HappenedThisTurn(CombatState));
        if (attacksThisTurn != 1)
            return;

        Flash();
        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = CombatState.CreateCard<Debordement>(Owner.Player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
    }
}
