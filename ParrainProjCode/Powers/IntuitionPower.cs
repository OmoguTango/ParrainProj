using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = energy needed. Once the owner has spent Amount energy, the next card they play costs 0, then this power
/// is removed. The icon shows the energy left (countdown carries over between turns). Instanced: one per card played.
/// The free play mirrors vanilla FreeSkillPower: Late cost hook for cards in Hand/Play, consumed in BeforeCardPlayed.
/// </summary>
public class IntuitionPower : ParrainProjPower
{
    private class Data
    {
        public int energySpent;
        public bool armed;
        // The card whose cost finished the countdown; its own play must not use up the free card.
        public CardModel? triggerCard;
        // The card this copy made free, so other armed copies don't also spend themselves on it.
        public CardModel? consumedBy;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => Math.Max(0, Amount - GetInternalData<Data>().energySpent);

    protected override object InitInternalData() => new Data();

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        Data data = GetInternalData<Data>();
        if (card.Owner.Creature != Owner || amount <= 0 || data.armed)
            return Task.CompletedTask;

        data.energySpent += amount;
        if (data.energySpent >= Amount)
        {
            data.armed = true;
            data.triggerCard = card;
            Flash();
        }
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!GetInternalData<Data>().armed || card.Owner.Creature != Owner || !InHandOrPlay(card))
            return false;

        modifiedCost = 0m;
        return true;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        Data data = GetInternalData<Data>();
        CardModel card = cardPlay.Card;
        if (!data.armed || data.consumedBy != null || card.Owner.Creature != Owner || !InHandOrPlay(card))
            return;

        if (card == data.triggerCard)
        {
            data.triggerCard = null;
            return;
        }

        // Several armed copies all see this play; only the first one spends itself on it.
        if (Owner.Powers.OfType<IntuitionPower>().Any(p => p != this && p.GetInternalData<Data>().consumedBy == card))
            return;

        data.consumedBy = card;
        await PowerCmd.Remove(this);
    }

    private static bool InHandOrPlay(CardModel card) => card.Pile?.Type is PileType.Hand or PileType.Play;
}
