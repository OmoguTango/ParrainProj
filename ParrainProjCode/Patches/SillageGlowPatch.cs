using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ParrainProj.ParrainProjCode.Cards;

namespace ParrainProj.ParrainProjCode.Patches;

/// <summary>
/// Vanilla hand cards only glow cyan (playable), gold or red: NHandCardHolder.UpdateCard picks the colour and
/// Flash reuses it. These postfixes recolour an <see cref="ISillageGlowCard"/> purple or green instead, under the
/// same conditions vanilla uses for gold (playable, own play phase, no hand selection running). A red glow wins.
/// The hand re-runs UpdateCard on every combat state change, which includes Sillage's amount changing.
/// </summary>
[HarmonyPatch(typeof(NHandCardHolder))]
internal static class SillageGlowPatch
{
    private static readonly Color Purple = new(0.70f, 0.30f, 1f, 0.98f);
    private static readonly Color Green = new(0.25f, 0.90f, 0.30f, 0.98f);

    [HarmonyPostfix]
    [HarmonyPatch(nameof(NHandCardHolder.UpdateCard))]
    private static void UpdateCardPostfix(NHandCardHolder __instance)
    {
        if (__instance.IsNodeReady() && TryGetColor(__instance, out Color color))
            __instance.CardNode!.CardHighlight.Modulate = color;
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(NHandCardHolder.Flash))]
    private static void FlashPostfix(NHandCardHolder __instance, Control ____flash)
    {
        // Flash has already started tweening the alpha, so only the RGB is replaced.
        if (GodotObject.IsInstanceValid(____flash) && TryGetColor(__instance, out Color color))
            ____flash.Modulate = new Color(color.R, color.G, color.B, ____flash.Modulate.A);
    }

    private static bool TryGetColor(NHandCardHolder holder, out Color color)
    {
        color = default;
        CardModel? card = holder.CardNode?.Model;
        if (card is not ISillageGlowCard glowCard || !CombatManager.Instance.IsInProgress)
            return false;
        if (NPlayerHand.Instance?.IsInCardSelection == true || card.ShouldGlowRed || !card.CanPlay())
            return false;
        if (card.Owner?.PlayerCombatState?.Phase != PlayerTurnPhase.Play)
            return false;

        switch (glowCard.CurrentSillageGlow)
        {
            case SillageGlow.Primary:
                color = Purple;
                return true;
            case SillageGlow.Secondary:
                color = Green;
                return true;
            default:
                return false;
        }
    }
}
