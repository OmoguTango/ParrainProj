using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>At the start of the owner's turn, add Amount Essential Oil Mists to their hand.</summary>
[CustomID("PARRAIN-AROMATHERAPY_POWER")]
public class AromatherapyPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Whether the added cards are upgraded; see <see cref="AromatherapyPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<EssentialOilMist>(AddsUpgradedCards)];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();

        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = CombatState.CreateCard<EssentialOilMist>(player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, player);
    }
}
