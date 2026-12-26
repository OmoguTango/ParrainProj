using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-SYNERGY")]
public class Synergy() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    // CalculationBase (0) + CalculationExtra (2) per card in the Field.
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedBlock(0, static (card, _) =>
            // No Field outside combat (e.g. the deck view).
            card.CombatState == null ? 0 : CardPile.GetCards(card.Owner, FieldPile.FieldType).Count(), 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    protected override void OnUpgrade() => DynamicVars.CalculationExtra.UpgradeValueBy(1M);
}
