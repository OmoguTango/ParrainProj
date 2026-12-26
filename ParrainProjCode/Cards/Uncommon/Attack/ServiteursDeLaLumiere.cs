using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SERVITEURS_DE_LA_LUMIERE")]
public class ServiteursDeLaLumiere() : ParrainProjCard(3,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy), ISillageGlowCard
{
    private const int SillageThreshold = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) > SillageThreshold ? SillageGlow.Primary : SillageGlow.None;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(30M, ValueProp.Move),
        new PowerVar<VulnerablePower>(3M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

        if (SillagePower.GetValue(Owner.Creature) > SillageThreshold)
            await CommonActions.Apply<VulnerablePower>(choiceContext, play.Target, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6M);
        DynamicVars.Vulnerable.UpgradeValueBy(2M);
    }
}
