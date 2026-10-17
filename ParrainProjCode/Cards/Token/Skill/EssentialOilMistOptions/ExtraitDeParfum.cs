using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Cards;

// Option card shown by EssentialOilMist's choose-a-card screen; the effect (Sillage +1) is applied by EssentialOilMist.
public class ExtraitDeParfum() : ParrainProjCard(-1,
    CardType.Skill, CardRarity.Token,
    TargetType.None)
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => Task.CompletedTask;
}
