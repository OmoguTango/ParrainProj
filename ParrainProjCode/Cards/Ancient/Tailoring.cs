using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-TAILORING")]
public class Tailoring() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Ancient,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageThreshold = 3;
    private const int SillageLoss = 3;
    private const int SillageGain = 2;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) > SillageThreshold ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(10M, ValueProp.Move),
        new PowerVar<DexterityPower>(3M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromPower<DexterityPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int sillage = SillagePower.GetValue(Owner.Creature);
        if (sillage > SillageThreshold)
        {
            await CommonActions.CardBlock(this, play);
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, sillage - SillageLoss);
        }
        else
        {
            await CommonActions.ApplySelf<TailoringDexterityPower>(choiceContext, this,
                DynamicVars[nameof(DexterityPower)].IntValue);
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, sillage + SillageGain);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5M);
        DynamicVars[nameof(DexterityPower)].UpgradeValueBy(2M);
    }
}
