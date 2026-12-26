using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-A_VAINCRE_SANS_PERIL_ON_TRIOMPHE_SANS_GLOIRE")]
public class AVaincreSansPerilOnTriompheSansGloire() : ParrainProjCard(0,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override bool HasEnergyCostX => true;

    // CalculationBase (18) - ExtraDamage (4, upgraded 2) per card played this turn, floored at 0.
    // ExtraDamage stays positive and the count is negated, as in vanilla PreciseCut, so the text reads "4 less".
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedDamage(18, static (card, _) =>
        {
            // Same count as Duel; this card's own play isn't finished yet, so it doesn't count itself.
            int played = CombatManager.Instance.History.CardPlaysFinished
                .Count(e => e.CardPlay.Card.Owner == card.Owner && e.HappenedThisTurn(card.CombatState));
            // Cap as a decimal so the damage stops at exactly 0 (e.g. 18 / 4 = 4.5).
            decimal cap = card.DynamicVars.CalculationBase.BaseValue / card.DynamicVars.ExtraDamage.BaseValue;
            return -Math.Min(played, cap);
        }, 4)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int hits = ResolveEnergyXValue();
        if (hits > 0)
            await CommonActions.CardAttack(this, play, hits, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

        // Vanilla VoidForm; same as WarmUp.
        PlayerCmd.EndTurn(Owner, canBackOut: false);
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(-2M);
}
