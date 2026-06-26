using HarmonyLib;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using ParrainProj.ParrainProjCode.Character;
using ParrainProj.ParrainProjCode.Powers;

namespace ParrainProj.ParrainProjCode.Patches;

[HarmonyPatch(typeof(CombatManager), "SetupPlayerTurn")]
public static class DiceCombatPatch
{
    public static void Postfix(Player player)
    {
        if (player.CharacterModel is not ParrainProj) return;
        if (player.Creature.HasPower<DicePower>()) return;
        _ = CommonActions.Apply<DicePower>(player.Creature, null, (decimal)DicePower.MinValue, false);
    }
}
