using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Cards;

// Option card shown by Composing's selection grid; the effect (set Sillage to 5) is applied by Composing.
public class Sandalwood() : ParrainProjCard(-1,
    CardType.Skill, CardRarity.Token,
    TargetType.None), IComposingOption
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => Task.CompletedTask;
}