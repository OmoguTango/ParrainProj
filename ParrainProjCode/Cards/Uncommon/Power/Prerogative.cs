using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-PREROGATIVE")]
public class Prerogative() : ParrainProjCard(0,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<PrerogativePower>(1),
        new CardsVar(2)
    ];

    // One stack per copy (the first card played each turn per stack costs more); the power adds up each copy's draw,
    // so a Prerogative and a Prerogative+ together draw 2 + 3.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.ApplySelf<PrerogativePower>(choiceContext, this);
        Owner.Creature.GetPower<PrerogativePower>()?.AddDraw(DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
