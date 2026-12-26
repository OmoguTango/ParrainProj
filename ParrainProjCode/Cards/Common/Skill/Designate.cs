using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-DESIGNATE")]
public class Designate() : ParrainProjFieldCard(2,
    CardType.Skill, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int TurnsInField = 2;
    private const int FouettesPerEnergy = 1;

    protected override FieldExpiry Expiry => FieldExpiry.Turns;
    protected override int FieldDuration => TurnsInField;
    protected override PileType ExitPile => PileType.Exhaust;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<VulnerablePower>(2M)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VulnerablePower>(),
        EnergyHoverTip,
        HoverTipFactory.FromCard<Fouette>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await CommonActions.Apply<VulnerablePower>(choiceContext, play.Target, this);
    }

    protected override async Task OnFieldEnergySpent(CardModel card, int amount)
    {
        ShowGlow();

        List<CardModel> cards = [];
        for (int i = 0; i < amount * FouettesPerEnergy; i++)
            cards.Add(CombatState.CreateCard<Fouette>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Vulnerable.UpgradeValueBy(2M);
}
