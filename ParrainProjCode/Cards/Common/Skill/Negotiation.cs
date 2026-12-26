using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-NEGOTIATION")]
public class Negotiation() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int TurnsInField = 2;

    // Entering on turn N, it fires at the end of turns N and N+1, then moves to the discard pile.
    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8M, ValueProp.Move),
        // Strength each enemy loses at the end of each of your turns while this is in the Field.
        new PowerVar<StrengthPower>(1M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    // Weakens every enemy for their coming turn; the wrapper gives the Strength back at the end of that enemy's turn.
    protected override async Task OnFieldTurnEnd(PlayerChoiceContext choiceContext)
    {
        ShowGlow();

        // Vanilla PiercingWail applies per hittable enemy.
        foreach (Creature enemy in CombatState.HittableEnemies)
            await PowerCmd.Apply<NegotiationStrengthPower>(choiceContext, enemy, DynamicVars.Strength.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4M);
}
