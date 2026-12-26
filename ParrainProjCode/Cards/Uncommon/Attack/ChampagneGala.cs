using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-CHAMPAGNE_GALA")]
public class ChampagneGala() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    private const int HitCount = 2;
    private const int SillageGain = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4M, ValueProp.Move)
    ];

    // RandomEnemy re-rolls the target per hit (same as Stonesetting).
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, HitCount, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);
        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillagePower.GetValue(Owner.Creature) + SillageGain);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2M);
}
