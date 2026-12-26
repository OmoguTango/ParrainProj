using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// At the start of the owner's turn, add Amount Fouettés to their hand if Sillage is odd (1/3/5),
/// otherwise Amount Esquives.
/// </summary>
[CustomID("PARRAIN-CARNIVAL_POWER")]
public class CarnivalPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Whether the added cards are upgraded; see <see cref="CarnivalPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<Fouette>(AddsUpgradedCards),
        HoverTipFactory.FromCard<Esquive>(AddsUpgradedCards)
    ];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();

        // Sillage runs 1-6, so odd means 1, 3 or 5.
        bool odd = SillagePower.GetValue(Owner) % 2 == 1;
        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = odd
                ? CombatState.CreateCard<Fouette>(player)
                : CombatState.CreateCard<Esquive>(player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, player);
    }
}
