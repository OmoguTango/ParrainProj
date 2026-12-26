using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-MATURATION")]
public class Maturation() : ParrainProjFieldCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int TurnsInField = 3;
    private const int MistsPerTurn = 1;

    // Entering on turn N it leaves at the end of turn N+2, so Mists arrive at the start of turns N+1 and N+2.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<EssentialOilMist>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();

        List<CardModel> cards = [];
        for (int i = 0; i < MistsPerTurn; i++)
        {
            CardModel mist = CombatState.CreateCard<EssentialOilMist>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(mist);
            cards.Add(mist);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2M);
}
