using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

// Option card shown by Composing's selection grid; the effect (set Sillage to 5) is applied by Composing.
[CustomID("PARRAIN-SANDALWOOD")]
public class Sandalwood() : ParrainProjCard(-1,
    CardType.Skill, CardRarity.Token,
    TargetType.None), IComposingOption
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => Task.CompletedTask;
}