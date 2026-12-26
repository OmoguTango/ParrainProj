using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SILENCE")]
public class Silence() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const string TurnsKey = "Turns";

    // Entering on turn N with 5 turns, it leaves at the end of turn N+4, so it applies at the start of turns N+1 to N+4.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<WeakPower>(1M),
        new PowerVar<VulnerablePower>(1M),
        // Turns it stays in the Field.
        new DynamicVar(TurnsKey, 5M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();
        await CommonActions.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, this);
        await CommonActions.Apply<VulnerablePower>(choiceContext, CombatState.HittableEnemies, this);
    }

    protected override void OnUpgrade() => DynamicVars[TurnsKey].UpgradeValueBy(2M);
}
