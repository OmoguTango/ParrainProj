using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Patches;

/// <summary>
/// The vanilla grid fits as many columns as its width allows (5 at 1080p), so Composing's 6 options split 5 + 1.
/// Cap that one grid at 3 columns; the grid centres itself from Columns, so the result is two centred rows of 3.
/// </summary>
[HarmonyPatch(typeof(NCardGrid), "Columns", MethodType.Getter)]
internal static class ComposingGridColumnsPatch
{
    private const int ComposingColumns = 3;

    [HarmonyPostfix]
    private static void Postfix(List<CardModel> ____cards, ref int __result)
    {
        if (____cards.Count > 0 && ____cards[0] is IComposingOption)
            __result = Math.Min(__result, ComposingColumns);
    }
}
