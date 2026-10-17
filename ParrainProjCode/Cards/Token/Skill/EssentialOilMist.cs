using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class EssentialOilMist() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.Self)
{
    private const int SillageStep = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<ExtraitDeParfum>(),
        HoverTipFactory.FromCard<EauDeCologne>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        List<CardModel> options = [
            CombatState.CreateCard<ExtraitDeParfum>(Owner),
            CombatState.CreateCard<EauDeCologne>(Owner)
        ];

        CardModel? choice = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner);
        if (choice == null)
            return;

        int step = choice is ExtraitDeParfum ? SillageStep : -SillageStep;
        await SillagePower.SetValue(choiceContext, Owner.Creature, this,
            SillagePower.GetValue(Owner.Creature) + step);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
