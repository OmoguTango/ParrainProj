using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-BOUQUET")]
public class Bouquet() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.AllEnemies), ISillageGlowCard
{
    private const int SillageTarget = 1;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageTarget ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<WeakPower>(2M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) == SillageTarget)
            await CommonActions.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, this);
        else
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
    }

    protected override void OnUpgrade() => DynamicVars.Weak.UpgradeValueBy(1M);
}
