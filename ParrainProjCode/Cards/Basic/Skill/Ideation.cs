using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class Ideation() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Basic,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageThreshold = 2;
    private const int SillageGain = 2;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) > SillageThreshold ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(9M, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int sillage = SillagePower.GetValue(Owner.Creature);
        if (sillage > SillageThreshold)
            await CommonActions.CardBlock(this, play);
        else
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, sillage + SillageGain);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3M);
}
