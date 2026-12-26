using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// One-shot: once the owner has spent EnergyNeeded energy, the Hone that applied this power gains Amount block for
/// the rest of combat, then this power is removed. The icon shows the energy left (countdown carries over between
/// turns). Instanced: one per card played, each tied to its own Hone.
/// </summary>
[CustomID("PARRAIN-HONE_POWER")]
public class HonePower : ParrainProjPower
{
    private const int EnergyNeeded = 3;

    private class Data
    {
        public int energySpent;
        public Hone? card;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent;

    protected override object InitInternalData() => new Data();

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        GetInternalData<Data>().card = cardSource as Hone;
        return base.AfterApplied(applier, cardSource);
    }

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
        data.card?.BuffFromHone(Amount);
        await PowerCmd.Remove(this);
    }
}
