using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Every EnergyNeeded energy the owner spends, deal Amount damage to all enemies.
/// The icon shows the energy left until the next trigger (vanilla OrbitPower pattern). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-FLAMBE_POWER")]
public class FlambePower : ParrainProjPower
{
    private const int EnergyNeeded = 9;

    private class Data
    {
        public int energySpent;
        public int triggerCount;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Each Flambé played gets its own icon and countdown instead of merging (vanilla Orbit).
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent % EnergyNeeded;

    protected override object InitInternalData() => new Data();

    public override async Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner.Creature != Owner || amount <= 0)
            return;

        // Same bookkeeping as OrbitPower: one X-cost card can cross the threshold more than once.
        Data data = GetInternalData<Data>();
        data.energySpent += amount;
        int triggers = data.energySpent / EnergyNeeded - data.triggerCount;
        for (int i = 0; i < triggers; i++)
        {
            Flash();
            // Vanilla BlackHolePower: hook has no choice context.
            await CreatureCmd.Damage(new BlockingPlayerChoiceContext(), CombatState.HittableEnemies, Amount, ValueProp.Unpowered, Owner, null, null);
        }
        data.triggerCount += triggers;
        InvokeDisplayAmountChanged();
    }
}
