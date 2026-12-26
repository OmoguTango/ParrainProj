using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-ENIGMATIC")]
public class Enigmatic() : ParrainProjFieldCard(3,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int TurnsInField = 3;
    private const int CardsPlayedPerTurn = 1;

    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    // Vanilla Havoc: play the top card of the draw pile for free and exhaust it.
    protected override async Task OnFieldTurnEnd(PlayerChoiceContext choiceContext)
    {
        ShowGlow();
        await CardPileCmd.AutoPlayFromDrawPile(choiceContext, Owner, CardsPlayedPerTurn, CardPilePosition.Top, forceExhaust: true);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
