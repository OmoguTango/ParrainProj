using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = energy needed. Once the owner has spent Amount energy, play a random card from their draw pile, then this
/// power is removed. The icon shows the energy left (countdown carries over between turns). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-INTUITION_POWER")]
public class IntuitionPower : ParrainProjPower
{
    private class Data
    {
        public int energySpent;
        public bool armed;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => Math.Max(0, Amount - GetInternalData<Data>().energySpent);

    protected override object InitInternalData() => new Data();

    // AfterEnergySpent has no choice context to auto-play with, so it only arms the power;
    // the play happens once the card that paid the energy has resolved (AfterCardPlayed).
    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        Data data = GetInternalData<Data>();
        if (card.Owner.Creature != Owner || amount <= 0 || data.armed)
            return Task.CompletedTask;

        data.energySpent += amount;
        if (data.energySpent >= Amount)
            data.armed = true;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Data data = GetInternalData<Data>();
        if (!data.armed || cardPlay.Card.Owner.Creature != Owner)
            return;

        // Disarm first: the auto-played card fires AfterCardPlayed too.
        data.armed = false;
        Flash();
        // Vanilla Mayhem/Cascade (not Havoc's forced Exhaust), from a random position.
        await CardPileCmd.AutoPlayFromDrawPile(choiceContext, Owner.Player, 1, CardPilePosition.Random, forceExhaust: false);
        await PowerCmd.Remove(this);
    }
}
