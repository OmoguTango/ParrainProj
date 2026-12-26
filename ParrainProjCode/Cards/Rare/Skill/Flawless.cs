using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Cards;

[CustomID("PARRAIN-FLAWLESS")]
public class Flawless() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip, HoverTipFactory.FromCard<Esquive>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CardModel esquive = CombatState.CreateCard<Esquive>(Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(esquive);
        await CardPileCmd.AddGeneratedCardsToCombat([esquive], PileType.Hand, Owner);

        // The power remembers this card and brings it back from the discard pile.
        await CommonActions.ApplySelf<FlawlessPower>(choiceContext, this, 1);
    }
}
