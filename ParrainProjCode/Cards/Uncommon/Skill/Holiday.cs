using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-HOLIDAY")]
public class Holiday() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const string HealKey = "Heal";
    private const string PlaysKey = "Plays";

    protected override FieldExpiry Expiry => FieldExpiry.CardsPlayed;
    protected override int FieldDuration => DynamicVars[PlaysKey].IntValue;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        // HP healed at the start of each of your turns while this is in the Field.
        new DynamicVar(HealKey, 4M),
        // Cards you play before it leaves the Field.
        new DynamicVar(PlaysKey, 7M)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    protected override async Task OnFieldTurnStart(PlayerChoiceContext choiceContext)
    {
        ShowGlow();
        await CreatureCmd.Heal(Owner.Creature, DynamicVars[HealKey].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars[PlaysKey].UpgradeValueBy(3M);
}
