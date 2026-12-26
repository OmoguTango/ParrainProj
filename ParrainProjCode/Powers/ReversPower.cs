using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// One-shot: once the owner has spent EnergyNeeded energy, add Amount Flow in Rhythm to their hand and remove
/// this power. The icon shows the energy left (countdown carries over between turns). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-REVERS_POWER")]
public class ReversPower : ParrainProjPower
{
    private const int EnergyNeeded = 2;

    private class Data
    {
        public int energySpent;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent;

    /// <summary>Whether the added cards are upgraded; see <see cref="ReversPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<FlowInRhythm>(AddsUpgradedCards)];

    protected override object InitInternalData() => new Data();

    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner.Creature != Owner || amount <= 0)
            return;

        Data data = GetInternalData<Data>();
        data.energySpent += amount;
        if (data.energySpent < EnergyNeeded)
        {
            InvokeDisplayAmountChanged();
            return;
        }

        Flash();
        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel flow = CombatState.CreateCard<FlowInRhythm>(Owner.Player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(flow);
            cards.Add(flow);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
        await PowerCmd.Remove(this);
    }
}
