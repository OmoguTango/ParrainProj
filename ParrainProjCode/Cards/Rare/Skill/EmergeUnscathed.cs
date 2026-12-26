using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-EMERGE_UNSCATHED")]
public class EmergeUnscathed() : ParrainProjCard(3,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // CalculationBase (45) - CalculationExtra (10) per card played this turn, floored at 0.
    // CalculationExtra stays positive and the count is negated, as in vanilla PreciseCut, so the text reads "10 less".
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedBlock(45, static (card, _) =>
        {
            // Same count as Duel; this card's own play isn't finished yet, so it doesn't count itself.
            int played = CombatManager.Instance.History.CardPlaysFinished
                .Count(e => e.CardPlay.Card.Owner == card.Owner && e.HappenedThisTurn(card.CombatState));
            // Cap as a decimal so the block stops at exactly 0 (e.g. 45 / 10 = 4.5), same as À Vaincre.
            decimal cap = card.DynamicVars.CalculationBase.BaseValue / card.DynamicVars.CalculationExtra.BaseValue;
            return -Math.Min(played, cap);
        }, 10)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(15M);
}
