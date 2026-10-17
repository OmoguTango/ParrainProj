using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>
/// At the start of the owner's turn, add Amount Fouettés to their hand if Sillage is even (2/4/6),
/// otherwise Amount Esquives.
/// </summary>
public class CarnivalPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Whether the added cards are upgraded; see <see cref="CarnivalPowerEnhanced"/>.</summary>
    protected virtual bool AddsUpgradedCards => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<Fouette>(),
        HoverTipFactory.FromCard<Esquive>()
    ];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player)
            return;

        Flash();

        // Sillage runs 1-6, so even means 2, 4 or 6.
        bool even = SillagePower.GetValue(Owner) % 2 == 0;
        List<CardModel> cards = [];
        for (int i = 0; i < Amount; i++)
        {
            CardModel card = even
                ? CombatState.CreateCard<Fouette>(player)
                : CombatState.CreateCard<Esquive>(player);
            if (AddsUpgradedCards)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, player);
    }
}
