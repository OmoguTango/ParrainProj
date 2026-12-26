using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// Amount = energy needed. One-shot: once the owner has spent Amount energy, they pick an Attack or Skill in hand and
/// add a copy of it to their hand, then this power is removed (silently if the hand has no Attack or Skill). The icon shows the energy left
/// (countdown carries over between turns). Instanced: one per card played.
/// </summary>
[CustomID("PARRAIN-CONCEALED_WEAPON_POWER")]
public class ConcealedWeaponPower : ParrainProjPower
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

    // AfterEnergySpent has no choice context, so the countdown only arms here and the pick happens once the
    // card that paid the energy has finished resolving (AfterCardPlayed carries one, like vanilla selection powers).
    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        Data data = GetInternalData<Data>();
        if (card.Owner.Creature != Owner || amount <= 0 || data.armed)
            return Task.CompletedTask;

        data.energySpent += amount;
        data.armed = data.energySpent >= Amount;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!GetInternalData<Data>().armed || cardPlay.Card.Owner != Owner.Player)
            return;

        if (!PileType.Hand.GetPile(Owner.Player).Cards.Any(IsCopyable))
        {
            await PowerCmd.Remove(this);
            return;
        }

        Flash();
        // Vanilla DualWield (which filters to Attacks and Powers).
        CardModel? selection = (await CardSelectCmd.FromHand(choiceContext, Owner.Player,
            new CardSelectorPrefs(SelectionScreenPrompt, 1), IsCopyable, this)).FirstOrDefault();
        if (selection != null)
            await CardPileCmd.AddGeneratedCardToCombat(selection.CreateClone(), PileType.Hand, Owner.Player);
        await PowerCmd.Remove(this);
    }

    private static bool IsCopyable(CardModel card) => card.Type is CardType.Attack or CardType.Skill;
}
