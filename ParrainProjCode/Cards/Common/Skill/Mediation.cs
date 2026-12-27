using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-MEDIATION")]
public class Mediation() : ParrainProjFieldCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int DazedPerTurn = 1;
    private const string PlaysKey = "Plays";

    protected override FieldExpiry Expiry => FieldExpiry.CardsPlayed;
    protected override int FieldDuration => DynamicVars[PlaysKey].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(10M, ValueProp.Move),
        // Cards played (after this one) before it moves to the Discard Pile.
        new DynamicVar(PlaysKey, 12M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Dazed>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    // Vanilla BlessedAntler: Dazed shuffled into a random spot in the draw pile.
    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();

        List<CardModel> cards = [];
        for (int i = 0; i < DazedPerTurn; i++)
            cards.Add(CombatState.CreateCard<Dazed>(Owner));
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Draw, Owner, CardPilePosition.Random));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2M);
        DynamicVars[PlaysKey].UpgradeValueBy(-3M);
    }
}
