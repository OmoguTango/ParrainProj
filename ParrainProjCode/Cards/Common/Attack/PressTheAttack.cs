using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-PRESS_THE_ATTACK")]
public class PressTheAttack() : ParrainProjFieldCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const string FieldDamageKey = "FieldDamage";
    private const string TurnsKey = "Turns";

    // Entering on turn N with 3 turns, it leaves at the end of turn N+2, so it hits at the start of turns N+1 and N+2.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8M, ValueProp.Move),
        // Damage to all enemies at the start of each of your turns while this is in the Field.
        new DynamicVar(FieldDamageKey, 3M),
        // Turns it stays in the Field.
        new DynamicVar(TurnsKey, 3M)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    // Unpowered like FlambePower: a passive trigger, not an attack, so attack modifiers like Strength don't apply.
    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();
        await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies, DynamicVars[FieldDamageKey].BaseValue,
            ValueProp.Unpowered, Owner.Creature, this, null);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2M);
        DynamicVars[TurnsKey].UpgradeValueBy(1M);
    }
}
