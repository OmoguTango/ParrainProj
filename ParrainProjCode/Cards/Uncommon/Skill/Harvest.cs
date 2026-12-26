using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-HARVEST")]
public class Harvest() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageTarget = 4;
    private const string ExtraBlockKey = "ExtraBlock";

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) < SillageTarget ? SillageGlow.Primary : SillageGlow.None;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // A second, named BlockVar for the separate gain (vanilla Glitterstream).
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5M, ValueProp.Move),
        new BlockVar(ExtraBlockKey, 3M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);

        if (SillagePower.GetValue(Owner.Creature) >= SillageTarget)
            return;

        // Its own block gain, so it triggers block effects (e.g. Dexterity) a second time (same call as Esquive).
        await CreatureCmd.GainBlock(Owner.Creature, (BlockVar)DynamicVars[ExtraBlockKey], play);
        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageTarget);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
