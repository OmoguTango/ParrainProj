using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-BAIT")]
public class Bait() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self), ISillageGlowCard
{
    private const int SillageRequired = 5;
    private const int SillageCost = 3;
    private const int FeintCount = 3;

    public SillageGlow CurrentSillageGlow =>
        SillagePower.GetValue(Owner.Creature) == SillageRequired ? SillageGlow.Primary : SillageGlow.None;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SillagePower>(), HoverTipFactory.FromCard<Feint>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (SillagePower.GetValue(Owner.Creature) != SillageRequired)
            return;

        List<CardModel> feints = [];
        for (int i = 0; i < FeintCount; i++)
            feints.Add(CombatState.CreateCard<Feint>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(feints, PileType.Hand, Owner);

        await SillagePower.SetValue(choiceContext, Owner.Creature, this, SillageRequired - SillageCost);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
