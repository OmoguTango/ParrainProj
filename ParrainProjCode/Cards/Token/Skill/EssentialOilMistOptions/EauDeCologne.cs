using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

// Option card shown by EssentialOilMist's choose-a-card screen; the effect (Sillage -1) is applied by EssentialOilMist.
[CustomID("PARRAIN-EAU_DE_COLOGNE")]
public class EauDeCologne() : ParrainProjCard(-1,
    CardType.Skill, CardRarity.Token,
    TargetType.None)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => Task.CompletedTask;
}
