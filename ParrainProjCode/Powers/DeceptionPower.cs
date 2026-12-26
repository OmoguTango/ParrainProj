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

/// <summary>The first time each turn the owner pays CostThreshold or more energy for a card, add Amount Feints to their hand.</summary>
[CustomID("PARRAIN-DECEPTION_POWER")]
public class DeceptionPower : ParrainProjPower
{
    private const int CostThreshold = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Feint>()];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // EnergySpent is the energy actually paid, so free and auto-played cards (0 spent) never count,
        // unlike EnergyValue (the cost even when free, used by vanilla IvoryTile).
        if (cardPlay.Card.Owner != Owner.Player || cardPlay.Resources.EnergySpent < CostThreshold || CombatState.CurrentSide != Owner.Side)
            return;

        // This play is already recorded, so the first such card this turn sees a count of 1 (same as SecondIntentionPower).
        int costlyPlaysThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == Owner.Player && e.CardPlay.Resources.EnergySpent >= CostThreshold
                && e.HappenedThisTurn(CombatState));
        if (costlyPlaysThisTurn != 1)
            return;

        Flash();
        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
            cards.Add(CombatState.CreateCard<Feint>(Owner.Player));
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
    }
}
