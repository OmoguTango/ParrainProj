using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// The first Amount Attacks the owner plays each turn deal double damage (triple for <see cref="AmbushPowerEnhanced"/>).
/// Whenever the owner plays a card, they lose Amount Dexterity this turn.
/// </summary>
[CustomID("PARRAIN-AMBUSH_POWER")]
public class AmbushPower : ParrainProjPower
{
    private class Data
    {
        // Cards that started play while this power existed (vanilla SubroutinePower), so the Ambush
        // that applied this power doesn't cost Dexterity itself.
        public readonly HashSet<CardModel> playsSeen = [];
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];

    protected override object InitInternalData() => new Data();

    // Vanilla DoubleDamagePower checks; PenNib's Play-pile check so the doubled damage also previews in hand.
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || cardSource == null || cardSource.Type != CardType.Attack)
            return 1m;

        int attacksThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == Owner.Player && e.CardPlay.Card.Type == CardType.Attack
                && e.HappenedThisTurn(CombatState));

        // While the attack is resolving its own play is already counted; in hand it isn't yet.
        bool resolving = cardSource.Pile?.Type == PileType.Play;
        int position = resolving ? attacksThisTurn : attacksThisTurn + 1;
        return position <= Amount ? DamageMultiplier : 1m;
    }

    /// <summary>2 here; <see cref="AmbushPowerEnhanced"/> (upgraded Ambush) makes it 3.</summary>
    protected virtual decimal DamageMultiplier => 2m;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner.Player)
            GetInternalData<Data>().playsSeen.Add(cardPlay.Card);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!GetInternalData<Data>().playsSeen.Remove(cardPlay.Card))
            return;

        Flash();
        await PowerCmd.Apply<AmbushDexterityPower>(choiceContext, Owner, Amount, Owner, null);
    }
}
