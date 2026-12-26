using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-EXTRACTION")]
public class Extraction() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7M, ValueProp.Move),
        new CardsVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip, HoverTipFactory.FromCard<EssentialOilMist>(IsUpgraded)];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power (same as Harvesting).
    // This card's own cost is paid before the power exists, so it never counts toward the countdown.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

        if (IsUpgraded)
            await CommonActions.ApplySelf<ExtractionPowerEnhanced>(choiceContext, this, DynamicVars.Cards.IntValue);
        else
            await CommonActions.ApplySelf<ExtractionPower>(choiceContext, this, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2M);
}
