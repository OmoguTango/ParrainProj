using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-FEAST")]
public class Feast() : ParrainProjCard(3,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageTarget = 5;
    private const int RetainTurns = 1;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageTarget ? SillageGlow.Primary : SillageGlow.Secondary;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SillagePower>(),
        EnergyHoverTip,
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) != SillageTarget)
        {
            await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
            return;
        }

        // Vanilla Convergence: RetainHandPower 1 keeps the hand at this turn's end, EnergyNextTurnPower pays out next turn.
        await CommonActions.ApplySelf<RetainHandPower>(choiceContext, this, RetainTurns);
        await CommonActions.ApplySelf<EnergyNextTurnPower>(choiceContext, this, DynamicVars.Energy.IntValue);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
