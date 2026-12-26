using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-ARTISTIC_TREASURES")]
public class ArtisticTreasures() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int energy = ResolveEnergyXValue();
        if (IsUpgraded)
            energy++;

        await CommonActions.ApplySelf<EnergyNextTurnPower>(choiceContext, this, energy);
    }
}
