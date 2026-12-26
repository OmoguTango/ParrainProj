using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Keywords;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>Whenever the owner plays a card with Stay on Field, gain Amount block.</summary>
[CustomID("PARRAIN-EXPERIENCED_PLAYER_POWER")]
public class ExperiencedPlayerPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromKeyword(ParrainProjKeywords.StayOnField)
    ];

    // Counts the play itself, so a Stay on Field card that another effect exhausts or redirects still counts.
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player || !cardPlay.Card.Keywords.Contains(ParrainProjKeywords.StayOnField))
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}
