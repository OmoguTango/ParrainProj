using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-FLOW_IN_RHYTHM")]
public class FlowInRhythm() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageThreshold = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) > SillageThreshold ? SillageGlow.Primary : SillageGlow.Secondary;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<StrengthPower>(1M),
        new PowerVar<DexterityPower>(1M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) > SillageThreshold)
            await CommonActions.ApplySelf<FlowInRhythmStrengthPower>(choiceContext, this,
                DynamicVars[nameof(StrengthPower)].IntValue);
        else
            await CommonActions.ApplySelf<FlowInRhythmDexterityPower>(choiceContext, this,
                DynamicVars[nameof(DexterityPower)].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(StrengthPower)].UpgradeValueBy(1M);
        DynamicVars[nameof(DexterityPower)].UpgradeValueBy(1M);
    }
}
