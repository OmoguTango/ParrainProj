using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>At the start of the owner's turn, if the Field holds any card, gain Amount Dexterity this turn.</summary>
[CustomID("PARRAIN-PERCEPTIVE_POWER")]
public class PerceptivePower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || !CardPile.GetCards(player, FieldPile.FieldType).Any())
            return;

        Flash();
        await PowerCmd.Apply<PerceptiveDexterityPower>(choiceContext, Owner, Amount, Owner, null);
    }
}
