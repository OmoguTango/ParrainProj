using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-ESSENTIAL_OIL_MIST")]
public class EssentialOilMist() : ParrainProjFieldCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.Self)
{
    private const string TurnsKey = "Turns";
    private const int SillageStep = 1;

    // Entering on turn N with 2 turns, it exhausts at the end of turn N+1, so the choice comes once, at the start of
    // turn N+1 (turns N+1 and N+2 upgraded).
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // Turns it stays in the Field, counting the turn it's played.
        new DynamicVar(TurnsKey, 2M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        HoverTipFactory.FromCard<ExtraitDeParfum>(),
        HoverTipFactory.FromCard<EauDeCologne>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();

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

    protected override void OnUpgrade() => DynamicVars[TurnsKey].UpgradeValueBy(1M);
}
