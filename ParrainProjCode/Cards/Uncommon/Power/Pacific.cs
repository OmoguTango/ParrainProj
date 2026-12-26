using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-PACIFIC")]
public class Pacific() : ParrainProjCard(2,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.ApplySelf<PacificPower>(choiceContext, this, DynamicVars.Cards.IntValue);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
