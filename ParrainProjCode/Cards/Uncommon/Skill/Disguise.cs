using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-DISGUISE")]
public class Disguise() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int SillageTarget = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DisguisePower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        EnergyHoverTip,
        HoverTipFactory.FromCard<Feint>(),
        HoverTipFactory.FromCard<Debordement>()
    ];

    // This card's own cost is paid before the power exists, so it never counts toward the countdown.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
        await CommonActions.ApplySelf<DisguisePower>(choiceContext, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
