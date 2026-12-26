using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Every AttacksNeeded Attacks the owner plays, add Amount Composings to their hand.
/// The icon shows the Attacks left until the next Composing (vanilla AutomationPower pattern). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-HARVESTING_POWER")]
public class HarvestingPower : ParrainProjPower
{
    private const int AttacksNeeded = 3;

    private class Data
    {
        public int attacksLeft = AttacksNeeded;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Each Harvesting played gets its own icon and countdown instead of merging (vanilla Orbit/Automation).
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => GetInternalData<Data>().attacksLeft;

    /// <summary>Whether the added cards are upgraded; see <see cref="HarvestingPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Composing>(AddsUpgradedCards)];

    protected override object InitInternalData() => new Data();

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player || cardPlay.Card.Type != CardType.Attack)
            return;

        Data data = GetInternalData<Data>();
        data.attacksLeft--;
        InvokeDisplayAmountChanged();
        if (data.attacksLeft > 0)
            return;

        data.attacksLeft = AttacksNeeded;
        InvokeDisplayAmountChanged();
        Flash();

        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = CombatState.CreateCard<Composing>(Owner.Player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
    }
}
