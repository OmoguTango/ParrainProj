using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SECRETE")]
public class Secrete() : ParrainProjCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int ExhaustCount = 3;
    private const int SillageThreshold = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) < SillageThreshold ? SillageGlow.Primary : SillageGlow.None;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        HoverTipFactory.FromCard<Feint>(IsUpgraded)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        IEnumerable<CardModel> selected = await CommonActions.SelectCards(this, CardSelectorPrefs.ExhaustSelectionPrompt,
            choiceContext, PileType.Hand, ExhaustCount);
        foreach (CardModel card in selected.ToList())
            await CardCmd.Exhaust(choiceContext, card);

        if (SillagePower.GetValue(Owner.Creature) >= SillageThreshold)
            return;

        CardModel feint = CombatState.CreateCard<Feint>(Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(feint);
        await CardPileCmd.AddGeneratedCardToCombat(feint, PileType.Hand, Owner);
    }
}
