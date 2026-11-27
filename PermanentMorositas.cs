#nullable disable
using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace DanteMorositasPermanent
{
    [BepInPlugin(GUID, Name, Version)]
    public class MorositasPlugin : BasePlugin
    {
        public const string GUID = "com.limbuscompany.morositaspermanent";
        public const string Name = "Dante Morositas Permanent";
        public const string Version = "1.0.2";

        public static ManualLogSource Logger;

        public override void Load()
        {
            Logger = Log;

            Harmony harmony = new Harmony(GUID);
            harmony.PatchAll(typeof(DanteAbility_Patches));

            Logger.LogInfo($"{Name} v{Version} loaded successfully!");
        }
    }

    [HarmonyPatch(typeof(DanteAbility_SkillLevelFromUnitAverageSetter))]
    public static class DanteAbility_Patches
    {
        // 1. Force 999 turns BEFORE round start logic runs
        [HarmonyPatch(nameof(DanteAbility_SkillLevelFromUnitAverageSetter.OnRoundStartAfterEvent))]
        [HarmonyPrefix]
        public static bool OnRoundStartAfterEvent_Prefix(DanteAbility_SkillLevelFromUnitAverageSetter __instance)
        {
            if (__instance == null || __instance.Pointer == IntPtr.Zero) return true;

            __instance._continuedTurn = 999;
            return true;
        }

        // 2. Force 999 turns BEFORE round end decrement runs
        [HarmonyPatch(nameof(DanteAbility_SkillLevelFromUnitAverageSetter.OnRoundEnd))]
        [HarmonyPrefix]
        public static bool OnRoundEnd_Prefix(DanteAbility_SkillLevelFromUnitAverageSetter __instance)
        {
            if (__instance == null || __instance.Pointer == IntPtr.Zero) return true;

            __instance._continuedTurn = 999;
            return true;
        }

        // 3. Block DeactivateDanteAbility from shutting down the skill boost
        [HarmonyPatch(nameof(DanteAbility_SkillLevelFromUnitAverageSetter.DeactivateDanteAbility))]
        [HarmonyPrefix]
        public static bool DeactivateDanteAbility_Prefix(DanteAbility_SkillLevelFromUnitAverageSetter __instance)
        {
            if (__instance == null || __instance.Pointer == IntPtr.Zero) return true;

            return false; // Prevent deactivation completely
        }
    }
}