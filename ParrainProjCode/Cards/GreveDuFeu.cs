using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ParrainProj.ParrainProjCode.Piles;

namespace ParrainProj.ParrainProjCode.Cards;

public class GreveDuFeu() : ParrainProjCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self), IFieldPileCard
{
    private int _playCounter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) => Task.CompletedTask;

    public async Task OnPlayerCardPlayed(HookPlayerChoiceContext ctx, CardModel playedCard, CardPlay play)
    {
        Creature? randomEnemy = null; // TODO: get random enemy from combat state
        if (randomEnemy != null)
            await DamageCmd.Attack(4M).FromCard((CardModel)this).Targeting(randomEnemy).WithHitFx("vfx/vfx_attack_slash").Execute(ctx);

        await CreatureCmd.GainBlock(this.Owner.Creature, 3M, play);

        _playCounter++;
        if (_playCounter >= 4)
        {
            _playCounter = 0;
            // TODO: exhaust this card from FieldPile
        }
    }

    protected override void OnUpgrade()
    {
    }
}
