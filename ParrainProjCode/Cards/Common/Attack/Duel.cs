using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ParrainProj.ParrainProjCode.Cards;

public class Duel() : ParrainProjCard(2,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamagePerCardPlayed = 6;

    // CalculationBase (24) - ExtraDamage (6) per card played this turn, capped so the damage stops at 0.
    // ExtraDamage stays positive and the count is negated, as in vanilla PreciseCut, so the text reads "6 less".
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedDamage(24, static (card, _) =>
        {
            // Same count vanilla Pinpoint/Stomp use; Duel's own play isn't finished yet, so it doesn't count itself.
            int played = CombatManager.Instance.History.CardPlaysFinished
                .Count(e => e.CardPlay.Card.Owner == card.Owner && e.HappenedThisTurn(card.CombatState));
            return -Math.Min(played, card.DynamicVars.CalculationBase.IntValue / DamagePerCardPlayed);
        }, DamagePerCardPlayed)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(6M);
}
