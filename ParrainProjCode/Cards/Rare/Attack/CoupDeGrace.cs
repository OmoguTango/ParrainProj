using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-COUP_DE_GRACE")]
public class CoupDeGrace() : ParrainProjCard(0,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private const int EnergyRequired = 7;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(20M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    // Energy paid for cards this turn (vanilla HelixDrill). Free and auto-played cards aren't recorded.
    protected override bool IsPlayable
    {
        get
        {
            if (CombatState == null)
                return true;
            int spent = CombatManager.Instance.History.Entries.OfType<EnergySpentEntry>()
                .Where(e => e.HappenedThisTurn(CombatState) && e.Actor.Player == Owner)
                .Sum(e => e.Amount);
            return spent >= EnergyRequired;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6M);
}
