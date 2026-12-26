using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-BRAND_AMBASSADOR")]
public class BrandAmbassador() : ParrainProjCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageRequired = 6;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageRequired ? SillageGlow.Primary : SillageGlow.None;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(12M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);

        // Applied after this card's own BeforeCardPlayed, so it never makes Brand Ambassador itself free.
        if (SillagePower.GetValue(Owner.Creature) == SillageRequired)
            await CommonActions.ApplySelf<BrandAmbassadorPower>(choiceContext, this, 1);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2M);
}
