using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-COFFEE_TIME")]
public class CoffeeTime() : ParrainProjCard(3,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self), ISillageGlowCard
{
    private const int CostReduction = 1;
    private const int SillageTarget = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageTarget ? SillageGlow.Primary : SillageGlow.None;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // Skip X-cost and no-cost (e.g. Unplayable) cards; vanilla Pinpoint/Stomp use AddThisTurn for "this turn" cost changes.
        foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.ToList())
            if (!card.EnergyCost.CostsX && card.EnergyCost.GetWithModifiers(CostModifiers.All) > 0)
                card.EnergyCost.AddThisTurn(-CostReduction);

        if (SillagePower.GetValue(Owner.Creature) != SillageTarget)
            return;

        // Vanilla Anger: clone this card into the discard pile.
        CardModel copy = CreateClone();
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Discard, Owner), 2.2f);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
