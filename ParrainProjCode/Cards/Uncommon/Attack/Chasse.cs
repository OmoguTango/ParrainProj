using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-CHASSE")]
public class Chasse() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    private const int FeintsAdded = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Feint>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);

        if (!CardPile.GetCards(Owner, FieldPile.FieldType).Any())
            return;

        List<CardModel> feints = [];
        for (int i = 0; i < FeintsAdded; i++)
            feints.Add(CombatState.CreateCard<Feint>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(feints, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
