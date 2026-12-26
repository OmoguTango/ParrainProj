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

[CustomID("PARRAIN-LIBERATE")]
public class Liberate() : ParrainProjCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(2M, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    // Vanilla Fiend Fire, with the Field in place of the hand: exhaust them all, then one hit per card exhausted.
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        List<CardModel> fieldCards = CardPile.GetCards(Owner, FieldPile.FieldType).ToList();
        foreach (CardModel card in fieldCards)
            await CardCmd.Exhaust(choiceContext, card);

        if (fieldCards.Count == 0)
            return;
        await CommonActions.CardAttack(this, play, fieldCards.Count, vfx: "vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1M);
}
