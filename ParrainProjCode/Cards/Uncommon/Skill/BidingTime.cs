using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-BIDING_TIME")]
public class BidingTime() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int EsquiveCount = 3;
    private const int PlaysToLeaveField = 20;

    protected override FieldExpiry Expiry => FieldExpiry.CardsPlayed;
    protected override int FieldDuration => PlaysToLeaveField;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Esquive>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        List<CardModel> cards = [];
        for (int i = 0; i < EsquiveCount; i++)
        {
            CardModel esquive = CombatState.CreateCard<Esquive>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(esquive);
            cards.Add(esquive);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}
