using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-TOURS_EN_L_AIR")]
public class ToursEnLAir() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int SillageGain = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromCard<FlowInRhythm>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        List<CardModel> cards = [];
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
            cards.Add(CombatState.CreateCard<FlowInRhythm>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);

        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillagePower.GetValue(Owner.Creature) + SillageGain);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1M);
}
