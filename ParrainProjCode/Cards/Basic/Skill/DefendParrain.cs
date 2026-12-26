using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-DEFEND_PARRAIN")]
public class DefendParrain() : ParrainProjCard(1,
    CardType.Skill, CardRarity.Basic,
    TargetType.Self)
{
    // Vanilla DefendIronclad: the Defend tag makes this a basic Defend for IsBasicStrikeOrDefend (Pandora's Box).
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5M, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardBlock(this, play);

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3M);
}
