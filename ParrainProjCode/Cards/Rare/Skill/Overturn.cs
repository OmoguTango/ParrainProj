using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-OVERTURN")]
public class Overturn() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageThreshold = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) < SillageThreshold ? SillageGlow.Primary : SillageGlow.None;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromCard<Debordement>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // Snapshot first: exhausting removes cards from the hand while we iterate.
        foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.ToList())
            await CardCmd.Exhaust(choiceContext, card);

        if (SillagePower.GetValue(Owner.Creature) >= SillageThreshold)
            return;

        List<CardModel> cards = [];
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            CardModel card = CombatState.CreateCard<Debordement>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(card);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}
