using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

public class Bloom() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AllEnemies)
{
    // CalculationBase (1) + ExtraDamage (2) per point of Sillage.
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        ..MakeCalculatedDamage(1, static (card, _) => SillagePower.GetValue(card.Owner.Creature), 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        => await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(3M);
}
