using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ParrainProj.ParrainProjCode.Piles;

// TODO: verify the exact type and method to patch — target whichever game method calls AfterCardPlayed on powers/relics
[HarmonyPatch(typeof(HookPlayerChoiceContext), "AfterCardPlayed")]
public static class FieldPileDispatcher
{
    [HarmonyPostfix]
    static void Postfix(HookPlayerChoiceContext __instance, CardModel card, CardPlay play)
    {
        _ = Dispatch(__instance, card, play);
    }

    static async Task Dispatch(HookPlayerChoiceContext ctx, CardModel card, CardPlay play)
    {
        foreach (var fieldCard in CardPile.GetCards(card.Owner, FieldPile.FieldType).OfType<IFieldPileCard>())
            await fieldCard.OnPlayerCardPlayed(ctx, card, play);
    }
}
