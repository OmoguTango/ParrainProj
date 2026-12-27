using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-ARIA")]
public class Aria() : ParrainProjCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<AriaPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        EnergyHoverTip,
        HoverTipFactory.FromCard<FlowInRhythm>(IsUpgraded)
    ];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power, which adds
    // upgraded Flow in Rhythms. Upgrading has no other effect (it used to add Innate until 2026-12-27).
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int amount = DynamicVars[nameof(AriaPower)].IntValue;
        if (IsUpgraded)
            await CommonActions.ApplySelf<AriaPowerEnhanced>(choiceContext, this, amount);
        else
            await CommonActions.ApplySelf<AriaPower>(choiceContext, this, amount);
    }
}
