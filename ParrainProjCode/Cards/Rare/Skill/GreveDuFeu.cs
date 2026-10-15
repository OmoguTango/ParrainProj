using BaseLib.Utils;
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
    private const int MaxTriggers = 4;
    private const double GlowDuration = 0.8;
    private const double GlowFadeDuration = 0.25;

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
        PileType pileType = base.GetResultPileTypeForCardPlay();
        return pileType != PileType.Discard ? pileType : FieldPile.FieldType;
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return;

        CardPile? pile = Pile;
        if (pile == null || pile.Type != FieldPile.FieldType)
            return;

        if (pile is FieldPile fieldPile)
            ShowGlow(fieldPile);

        // CommonActions.CardAttack doesn't support a TargetType.Self card, so the attack is built directly.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).TargetingRandomOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await CommonActions.CardBlock(this, cardPlay);
        await CardCmd.Exhaust(choiceContext, cardPlay.Card);

        _playCounter++;
        if (_playCounter >= MaxTriggers)
        {
            _playCounter = 0;
            await CardCmd.Exhaust(choiceContext, this);
        }
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card == this && oldPileType == FieldPile.FieldType)
        {
            foreach (NCardRareGlow glow in _activeGlows)
                glow.QueueFreeSafely();
            _activeGlows.Clear();
        }

        return base.AfterCardChangedPiles(card, oldPileType, clonedBy);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3M);
        DynamicVars.Block.UpgradeValueBy(3M);
    }

    private void ShowGlow(FieldPile fieldPile)
    {
        var nCard = fieldPile.GetNCard(this);
        if (nCard == null)
            return;

        var glow = NCardRareGlow.Create();
        if (glow == null)
            return;

        nCard.Body.AddChildSafely(glow);
        nCard.Body.MoveChildSafely(glow, 1);
        _activeGlows.Add(glow);

        var killTween = nCard.CreateTween();
        killTween.TweenInterval(GlowDuration);
        killTween.TweenCallback(Callable.From(() => FinishGlow(glow)));
    }

    private void FinishGlow(NCardRareGlow glow)
    {
        if (!_activeGlows.Remove(glow) || !GodotObject.IsInstanceValid(glow))
            return;

        glow.Kill();
        var freeTween = glow.CreateTween();
        freeTween.TweenInterval(GlowFadeDuration);
        freeTween.TweenCallback(Callable.From(glow.QueueFreeSafely));
    }
}
