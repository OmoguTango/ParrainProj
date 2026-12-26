using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-COERCE")]
public class Coerce() : ParrainProjFieldCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    private const string TurnsKey = "Turns";

    private Creature? _coercedTarget;

    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // Weak applied to the target for each Skill played while this is in the Field.
        new PowerVar<WeakPower>(1M),
        // Turns it stays in the Field.
        new DynamicVar(TurnsKey, 2M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    // The enemy this card was last played on. Only the combat copy may change it (AssertMutable, like Hone).
    private Creature? CoercedTarget
    {
        get => _coercedTarget;
        set
        {
            AssertMutable();
            _coercedTarget = value;
        }
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        CoercedTarget = play.Target;
        return Task.CompletedTask;
    }

    protected override async Task OnFieldCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Skill)
            return;
        // The target died or otherwise left the fight: nothing to apply to, but the card keeps counting down.
        if (CoercedTarget == null || !CombatState.HittableEnemies.Contains(CoercedTarget))
            return;

        ShowGlow();
        await PowerCmd.Apply<WeakPower>(choiceContext, CoercedTarget, DynamicVars.Weak.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[TurnsKey].UpgradeValueBy(1M);
}
