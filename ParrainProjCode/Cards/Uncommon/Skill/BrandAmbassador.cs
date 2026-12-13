using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class BrandAmbassador() : ParrainProjCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageThreshold = 4;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) > SillageThreshold ? SillageGlow.Primary : SillageGlow.None;

    // CalculationBase (12) + CalculationExtra (6) when Sillage is above the threshold.
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedBlock(12, static (card, _) => SillagePower.GetValue(card.Owner.Creature) > SillageThreshold ? 1M : 0M, 6)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2M);
        DynamicVars.CalculationExtra.UpgradeValueBy(2M);
    }
}
