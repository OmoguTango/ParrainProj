using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// One-shot: once the owner has spent EnergyNeeded energy, add Amount Feints and Amount Débordements to their hand
/// and remove this power. The icon shows the energy left (countdown carries over between turns). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-DISGUISE_POWER")]
public class DisguisePower : ParrainProjPower
{
    private const int EnergyNeeded = 4;

    private class Data
    {
        public int energySpent;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => EnergyNeeded - GetInternalData<Data>().energySpent;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Feint>(), HoverTipFactory.FromCard<Debordement>()];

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
            cards.Add(CombatState.CreateCard<Feint>(Owner.Player));
            cards.Add(CombatState.CreateCard<Debordement>(Owner.Player));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner.Player);
        await PowerCmd.Remove(this);
    }
}
