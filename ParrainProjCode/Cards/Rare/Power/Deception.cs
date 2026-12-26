using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-DECEPTION")]
public class Deception() : ParrainProjCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DeceptionPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Feint>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.ApplySelf<DeceptionPower>(choiceContext, this);

    protected override void OnUpgrade() => DynamicVars[nameof(DeceptionPower)].UpgradeValueBy(1M);
}
