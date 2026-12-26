using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-HARMONIZE")]
public class Harmonize() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageTarget = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageTarget ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        HoverTipFactory.FromCard<Fouette>(IsUpgraded),
        HoverTipFactory.FromCard<Esquive>(IsUpgraded)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) != SillageTarget)
        {
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
            return;
        }

        // BaseLib's CommonActions.GenerateCards only picks random cards, so specific cards are created the vanilla way (Shiv.CreateInHand, Splash).
        List<CardModel> cards = [
            CombatState.CreateCard<Fouette>(Owner),
            CombatState.CreateCard<Esquive>(Owner)
        ];
        if (IsUpgraded)
            foreach (CardModel card in cards)
                CardCmd.Upgrade(card);

        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}
