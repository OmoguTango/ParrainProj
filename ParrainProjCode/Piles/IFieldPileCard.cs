using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ParrainProj.ParrainProjCode.Piles;

public interface IFieldPileCard
{
    Task OnPlayerCardPlayed(HookPlayerChoiceContext ctx, CardModel playedCard, CardPlay play);
}
