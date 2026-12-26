using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-COMMERCE")]
public class Commerce() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int TurnsInField = 3;

    // Entering on turn N with 3 turns, it pays out at the end of turns N, N+1 and N+2, then exhausts.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;
    protected override PileType ExitPile => PileType.Exhaust;

    // Vanilla HandOfGreed: gold cards stay out of in-combat card generation so copies can't farm gold.
    public override bool CanBeGeneratedInCombat => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new GoldVar(7)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldTurnEnd(PlayerChoiceContext choiceContext)
    {
        ShowGlow();
        await PlayerCmd.GainGold(DynamicVars.Gold.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Gold.UpgradeValueBy(3M);
}
