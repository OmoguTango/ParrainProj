using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Powers;

/// <summary>The first time the owner plays a Skill during their turn, draw Amount cards.</summary>
public class SecondIntentionPower : ParrainProjPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // "During your turn" check as vanilla Tingsha/ChainsOfBindingPower.
        if (cardPlay.Card.Owner != Owner.Player || cardPlay.Card.Type != CardType.Skill || CombatState.CurrentSide != Owner.Side)
            return;

        // The play is recorded in CardPlaysStarted before OnPlay, so the first Skill this turn sees a count of 1
        // (vanilla JugglingPower counts the same list). Skills played before this power was applied still count.
        int skillsThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.Card.Owner == Owner.Player && e.CardPlay.Card.Type == CardType.Skill
                && e.HappenedThisTurn(CombatState));
        if (skillsThisTurn != 1)
            return;

        Flash();
        await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }
}
