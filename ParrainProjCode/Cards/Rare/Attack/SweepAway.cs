using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SWEEP_AWAY")]
public class SweepAway() : ParrainProjCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // CalculationBase (18) + ExtraDamage (4) per card in the Field.
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedDamage(18, static (card, _) =>
            // No Field outside combat (e.g. the deck view).
            card.CombatState == null ? 0 : CardPile.GetCards(card.Owner, FieldPile.FieldType).Count(), 4)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
