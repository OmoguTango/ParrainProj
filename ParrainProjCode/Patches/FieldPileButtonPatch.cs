using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ParrainProj.ParrainProjCode.Nodes;
using ParrainProjCharacter = ParrainProj.ParrainProjCode.Character.ParrainProj;

namespace ParrainProj.ParrainProjCode.Patches;

/// <summary>
/// BaseLib has no hook for when the combat UI learns the local player. Vanilla hands the player to its pile buttons in
/// NCombatUi.Activate, so the Field pile button is bound there too, and only when the local player is Parrain.
/// </summary>
[HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi.Activate))]
internal static class FieldPileButtonPatch
{
    [HarmonyPostfix]
    private static void Postfix(NCombatUi __instance, CombatState state)
    {
        Player? me = LocalContext.GetMe(state);
        if (me?.Character is ParrainProjCharacter)
            NFieldPileButton.For(__instance).Initialize(__instance, me);
    }
}
