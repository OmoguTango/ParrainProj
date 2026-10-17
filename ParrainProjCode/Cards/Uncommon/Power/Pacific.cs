using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class Pacific() : ParrainProjCard(2,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Debordement>()];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (IsUpgraded)
            await CommonActions.ApplySelf<PacificPowerEnhanced>(choiceContext, this, DynamicVars.Cards.IntValue);
        else
            await CommonActions.ApplySelf<PacificPower>(choiceContext, this, DynamicVars.Cards.IntValue);
    }
}
