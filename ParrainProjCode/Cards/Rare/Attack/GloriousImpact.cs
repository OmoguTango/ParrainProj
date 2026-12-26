using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-GLORIOUS_IMPACT")]
public class GloriousImpact(): ParrainProjFieldCard(1,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private const string TurnsKey = "Turns";
    private const string DamagePerPlayKey = "DamagePerPlay";

    private decimal _extraDamageFromField;

    // Entering on turn N with 5 turns, it returns to the hand at the end of turn N+4.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => DynamicVars[TurnsKey].IntValue;
    protected override PileType ExitPile => PileType.Hand;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7M, ValueProp.Move),
        // Damage added to this card for each card played while it is in the Field.
        new DynamicVar(DamagePerPlayKey, 1M),
        // Turns it stays in the Field.
        new DynamicVar(TurnsKey, 5M)
    ];

    // Required so the extra damage survives a downgrade (vanilla Rampage, like Hone).
    private decimal ExtraDamageFromField
    {
        get => _extraDamageFromField;
        set
        {
            AssertMutable();
            _extraDamageFromField = value;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    // Only this combat copy grows, not the deck version (vanilla Rampage).
    protected override Task OnFieldCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ShowGlow();
        decimal extra = DynamicVars[DamagePerPlayKey].BaseValue;
        DynamicVars.Damage.BaseValue += extra;
        ExtraDamageFromField += extra;
        return Task.CompletedTask;
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Damage.BaseValue += ExtraDamageFromField;
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5M);
}
