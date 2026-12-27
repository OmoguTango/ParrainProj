using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Every EnergyNeeded energy the owner spends, add Amount Flow in Rhythms to their hand.
/// The icon shows the energy left until the next trigger (vanilla OrbitPower pattern). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-ARIA_POWER")]
public class AriaPower : ParrainProjPower
{
    private const int EnergyNeeded = 3;

    private class Data
    {
        public int energySpent;
        public int triggerCount;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Each Aria played gets its own icon and countdown instead of merging (vanilla Orbit).
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent % EnergyNeeded;

    /// <summary>Whether the added cards are upgraded; see <see cref="AriaPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<FlowInRhythm>(AddsUpgradedCards)];

    protected override object InitInternalData() => new Data();

    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner.Creature != Owner || amount <= 0)
            return;

        // Same bookkeeping as OrbitPower: one X-cost card can cross the threshold more than once.
        Data data = GetInternalData<Data>();
        data.energySpent += amount;
        int triggers = data.energySpent / EnergyNeeded - data.triggerCount;
        data.triggerCount += Math.Max(triggers, 0);
        InvokeDisplayAmountChanged();
        if (triggers <= 0)
            return;

        Flash();
        List<CardModel> cards = [];
        for (int i = 0; i < triggers * Amount; i++)
        {
            CardModel flow = CombatState.CreateCard<FlowInRhythm>(Owner.Player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(flow);
            cards.Add(flow);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
    }
}
