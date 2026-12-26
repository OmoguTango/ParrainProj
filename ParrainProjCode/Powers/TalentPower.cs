using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Every EnergyNeeded energy the owner spends, upgrade Amount random upgradable cards in their hand.
/// The icon shows the energy left until the next trigger (vanilla OrbitPower pattern). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-TALENT_POWER")]
public class TalentPower : ParrainProjPower
{
    private const int EnergyNeeded = 3;

    private class Data
    {
        public int energySpent;
        public int triggerCount;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Each Talent played gets its own icon and countdown instead of merging (vanilla Orbit).
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent % EnergyNeeded;

    protected override object InitInternalData() => new Data();

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner.Creature != Owner || amount <= 0)
            return Task.CompletedTask;

        // Same bookkeeping as OrbitPower: one X-cost card can cross the threshold more than once.
        Data data = GetInternalData<Data>();
        data.energySpent += amount;
        int triggers = data.energySpent / EnergyNeeded - data.triggerCount;
        data.triggerCount += Math.Max(triggers, 0);
        InvokeDisplayAmountChanged();
        if (triggers <= 0)
            return Task.CompletedTask;

        Flash();
        for (int i = 0; i < triggers * Amount; i++)
        {
            // Re-read each time so the same card isn't picked twice; the card being played has already left the hand.
            // Same filter as vanilla Apotheosis: every vanilla Status/Curse sets MaxUpgradeLevel 0, so they're never picked.
            List<CardModel> upgradable = PileType.Hand.GetPile(Owner.Player).Cards.Where(c => c.IsUpgradable).ToList();
            if (upgradable.Count == 0)
                break;
            // Vanilla AggressionPower uses the CombatCardSelection stream for random hand/pile picks.
            CardModel? pick = Owner.Player.RunState.Rng.CombatCardSelection.NextItem(upgradable);
            if (pick != null)
                CardCmd.Upgrade(pick);
        }
        return Task.CompletedTask;
    }
}
