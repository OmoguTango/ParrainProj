using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SECOND_INTENTION")]
public class SecondIntention() : ParrainProjCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Debordement>(IsUpgraded)];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power (same as Harvesting).
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (IsUpgraded)
            await CommonActions.ApplySelf<SecondIntentionPowerEnhanced>(choiceContext, this, DynamicVars.Cards.IntValue);
        else
            await CommonActions.ApplySelf<SecondIntentionPower>(choiceContext, this, DynamicVars.Cards.IntValue);
    }
}
