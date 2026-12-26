using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-MACHIN33")]
public class Machin33() : ParrainProjFieldCard(3,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const string TurnsKey = "Turns";
    private const int FlowsPerEnergy = 1;

    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // Turns it stays in the Field.
        new DynamicVar(TurnsKey, 3M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        EnergyHoverTip,
        HoverTipFactory.FromCard<FlowInRhythm>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldEnergySpent(CardModel card, int amount)
    {
        ShowGlow();

        List<CardModel> cards = [];
        for (int i = 0; i < amount * FlowsPerEnergy; i++)
            cards.Add(CombatState.CreateCard<FlowInRhythm>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => DynamicVars[TurnsKey].UpgradeValueBy(1M);
}
