using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-PAINT")]
public class Paint() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Basic,
    TargetType.AnyEnemy)
{
    private const int SillageGain = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);
        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillagePower.GetValue(Owner.Creature) + SillageGain);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
