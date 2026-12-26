using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-GREVE_DU_FEU")]
public class GreveDuFeu() : ParrainProjFieldCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int MaxTriggers = 4;

    protected override FieldExpiry Expiry => FieldExpiry.CardsPlayed;
    protected override int FieldDuration => MaxTriggers;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3M, ValueProp.Move),
        new BlockVar(3M, ValueProp.Move)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ShowGlow();

        // CommonActions.CardAttack doesn't support a TargetType.Self card, so the attack is built directly.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, null).TargetingRandomOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await CommonActions.CardBlock(this, cardPlay);
        await CardCmd.Exhaust(choiceContext, cardPlay.Card);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3M);
        DynamicVars.Block.UpgradeValueBy(3M);
    }
}
