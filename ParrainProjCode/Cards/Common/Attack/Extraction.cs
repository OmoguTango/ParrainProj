using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class Extraction() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6M, ValueProp.Move),
        new CardsVar(1)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        EnergyHoverTip,
        HoverTipFactory.FromCard<Composing>(),
        HoverTipFactory.FromCard<EssentialOilMist>()
    ];

    // A power can't see its source card's upgrade, so the upgraded card applies its own power (same as Harvesting).
    // This card's own cost is paid before the power exists, so it never counts toward the countdown.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

        // Specific generated cards are created the vanilla way (Secrete, Overturn).
        CardModel composing = CombatState.CreateCard<Composing>(Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(composing);
        await CardPileCmd.AddGeneratedCardToCombat(composing, PileType.Hand, Owner);

        if (IsUpgraded)
            await CommonActions.ApplySelf<ExtractionPowerEnhanced>(choiceContext, this, DynamicVars.Cards.IntValue);
        else
            await CommonActions.ApplySelf<ExtractionPower>(choiceContext, this, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
