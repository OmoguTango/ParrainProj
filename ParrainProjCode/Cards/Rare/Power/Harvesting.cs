using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-HARVESTING")]
public class Harvesting() : ParrainProjCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Composing>(IsUpgraded)];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (IsUpgraded)
            await CommonActions.ApplySelf<HarvestingPowerEnhanced>(choiceContext, this, DynamicVars.Cards.IntValue);
        else
            await CommonActions.ApplySelf<HarvestingPower>(choiceContext, this, DynamicVars.Cards.IntValue);
    }
}
