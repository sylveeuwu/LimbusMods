#nullable disable

using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;

namespace RingHongLuShinMod
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class RingHongLuShinPlugin : BasePlugin
    {
        public const string GUID = "com.expertmodder.limbuscompany.ringhonglushin";
        public const string NAME = "Ring Hong Lu Shin Mod";
        public const string VERSION = "1.0.0";

        public static ManualLogSource Logger;

        public override void Load()
        {
            Logger = Log;

            // Initialize Harmony and apply all patches in this assembly
            Harmony harmony = new Harmony(GUID);
            harmony.PatchAll();

            Logger.LogInfo($"{NAME} v{VERSION} has loaded successfully!");
        }
    }

    [HarmonyPatch(typeof(BattleUnitModel), nameof(BattleUnitModel.OnStartBehaviour))]
    public static class BattleUnitModel_OnStartBehaviour_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(BattleUnitModel __instance, BattleActionModel action, BATTLE_EVENT_TIMING timing)
        {
            // Safety check to ensure action is not null
            if (action == null)
                return;

            // Check if the skill being used is Ring Nursefather Hong Lu's Skill 3 (ID: 1061403)
            int skillId = action.GetSkillID();

            if (skillId == 1061403 || skillId == 1111503)
            {
                // Apply the Shin buff to trigger the visual effect
                __instance.AddBuff_NonGiver(
                    BUFF_UNIQUE_KEYWORD.SojiRyoshuShin,
                    1,                          // stack
                    1,                          // turn
                    1,                          // activeRound
                    ABILITY_SOURCE_TYPE.SKILL,  // abilitySrcType
                    timing,                     // timing
                    action,                     // actionOrNull
                    out int addedStack,         // out addedStack
                    out int addedTurn,          // out addedTurn
                    out int overStack,          // out overStack
                    out int overTurn            // out overTurn
                );
            }
        }
    }
}