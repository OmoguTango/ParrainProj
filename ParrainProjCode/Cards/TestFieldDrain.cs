using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Piles;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class TestFieldDrain() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private int _playCounter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3M, ValueProp.Move),
        new BlockVar(3M, ValueProp.Move)
    ];

    protected override bool IsPlayable =>
        CardPile.GetCards(Owner, FieldPile.FieldType).Count() < FieldPile.MaxCapacity;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillagePower.GetValue(Owner.Creature) - 3);

    protected override PileType GetResultPileTypeForCardPlay()
    {
        PileType pileTypeForCardPlay = base.GetResultPileTypeForCardPlay();
        return pileTypeForCardPlay != PileType.Discard ? pileTypeForCardPlay : FieldPile.FieldType;
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        TestFieldDrain card = this;

        if (cardPlay.Card.Owner != card.Owner)
            return;

        CardPile? pile = card.Pile;
        if (pile == null || pile.Type != FieldPile.FieldType)
            return;

        _playCounter++;
        if (_playCounter >= 10)
        {
            _playCounter = 0;
            await CardCmd.Discard(choiceContext, card);
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3M);
        this.DynamicVars.Block.UpgradeValueBy(3M);
    }
}
