using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using ParrainProj.ParrainProjCode.Relics;

namespace ParrainProj.ParrainProjCode.Patches;

/// <summary>
/// Touch of Orobas (an option of the Ancient Orobas) replaces the starter relic with its upgrade, looked up in a private
/// table of vanilla starters; any other starter gets Circlet. BaseLib has no hook for that table, so map Formula Journal
/// to Formula Compilation here. Returns the canonical model, as the vanilla table does.
/// </summary>
[HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
internal static class TouchOfOrobasPatch
{
    [HarmonyPostfix]
    private static void Postfix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (starterRelic is FormulaJournal)
            __result = ModelDb.Relic<FormulaCompilation>();
    }
}
