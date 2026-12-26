using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-MON_FOYER_EST_LE_SUPREME_DU_MONDE")]
public class MonFoyerEstLeSupremeDuMonde() : ParrainProjCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy), ISillageGlowCard
{
    private const int HitCount = 6;
    private const int SillageTarget = 6;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageTarget ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) == SillageTarget)
            await CommonActions.CardAttack(this, play, HitCount, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);
        else
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1M);
}
