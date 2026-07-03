using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

public class GreveDuFeu() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private int _playCounter;
    private readonly List<NCardRareGlow> _activeGlows = new();

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3M, ValueProp.Move),
        new BlockVar(3M, ValueProp.Move)
    ];

    protected override bool IsPlayable =>
        CardPile.GetCards(Owner, FieldPile.FieldType).Count() < FieldPile.MaxCapacity;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override PileType GetResultPileTypeForCardPlay()
    {
        PileType pileTypeForCardPlay = base.GetResultPileTypeForCardPlay();
        return pileTypeForCardPlay != PileType.Discard ? pileTypeForCardPlay : FieldPile.FieldType;
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        GreveDuFeu card = this;

        if (cardPlay.Card.Owner != card.Owner)
            return;

        CardPile? pile = card.Pile;
        if (pile == null || pile.Type != FieldPile.FieldType)
            return;

        if (pile is FieldPile fieldPile)
        {
            var nCard = fieldPile.GetNCard(card);
            if (nCard != null)
            {
                var glow = NCardRareGlow.Create();
                if (glow != null)
                {
                    nCard.Body.AddChildSafely(glow);
                    nCard.Body.MoveChildSafely(glow, 1);
                    _activeGlows.Add(glow);
                    var killTween = nCard.CreateTween();
                    killTween.TweenInterval(0.8);
                    killTween.TweenCallback(Callable.From(() => FinishGlow(glow)));
                }
            }
        }

        AttackCommand attackCommand = await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue).FromCard((CardModel) card).TargetingRandomOpponents(card.CombatState).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        Decimal num = await CreatureCmd.GainBlock(card.Owner.Creature, card.DynamicVars.Block, cardPlay);
        await CardCmd.Exhaust(choiceContext, cardPlay.Card);
        _playCounter++;
        if (_playCounter >= 4)
        {
            _playCounter = 0;
            await CardCmd.Exhaust(choiceContext, card);
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3M);
        this.DynamicVars.Block.UpgradeValueBy(3M);
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == this && oldPileType == FieldPile.FieldType)
        {
            foreach (var glow in _activeGlows)
                glow.QueueFreeSafely();
            _activeGlows.Clear();
        }

        return base.AfterCardChangedPiles(card, oldPileType, clonedBy);
    }

    private void FinishGlow(NCardRareGlow glow)
    {
        if (!_activeGlows.Remove(glow) || !GodotObject.IsInstanceValid(glow))
            return;

        glow.Kill();
        var freeTween = glow.CreateTween();
        freeTween.TweenInterval(0.25);
        freeTween.TweenCallback(Callable.From(glow.QueueFreeSafely));
    }
}
