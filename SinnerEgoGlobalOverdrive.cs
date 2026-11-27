using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using LimbusCompany.Data;

namespace SinnerEgoGlobalOverdrive
{
    [BepInPlugin("com.filip.egoverdrive.all", "Sinner EGO Ultimate Overdrive", "1.0.0")]
    public class Plugin : BasePlugin
    {
        // Expose the logger so our patch class can use it for detailed error reporting
        public static ManualLogSource Logger;

        public override void Load()
        {
            Logger = Log;
            try
            {
                var harmony = Harmony.CreateAndPatchAll(typeof(EgoPassiveUltimatePatch));
                foreach (var method in harmony.GetPatchedMethods())
                {
                    Logger.LogInfo($"[Omni EGO] Successfully hooked into: {method.DeclaringType?.Name}.{method.Name}");
                }
                Logger.LogInfo($"[Omni EGO] Ultimate EGO Omni-Overdrive Sandbox Initialized!");
            }
            catch (Exception ex)
            {
                Logger.LogError($"[Omni EGO] Error during initialization patching: {ex}");
            }
        }
    }

    public static class EgoPassiveUltimatePatch
    {
        [HarmonyPatch(typeof(StageController), nameof(StageController.StartRound))]
        [HarmonyPostfix]
        public static void PostfixStageControllerStartRound()
        {
            Plugin.Logger.LogInfo("[Omni EGO] Hook Triggered via StageController.StartRound!");
            ExecutePassiveInjection();
        }

        [HarmonyPatch(typeof(BattleObjectManager), nameof(BattleObjectManager.Init))]
        [HarmonyPostfix]
        public static void PostfixBattleObjectManagerInit()
        {
            Plugin.Logger.LogInfo("[Omni EGO] Hook Triggered via BattleObjectManager.Init!");
            ExecutePassiveInjection();
        }

        private static void ExecutePassiveInjection()
        {
            try
            {
                var dataContainer = StaticDataManager.Instance.EgoList;
                if (dataContainer == null)
                {
                    Plugin.Logger.LogWarning("[Omni EGO] Cancelled: StaticDataManager.Instance.EgoList is null.");
                    return;
                }

                // 1. Gather EGO templates safely via direct type access
                var allEgoTemplates = ExtractAllEgoTemplates(dataContainer);
                if (allEgoTemplates == null || allEgoTemplates.Count == 0)
                {
                    Plugin.Logger.LogWarning("[Omni EGO] Cancelled: No EGO templates extracted from game files.");
                    return;
                }

                Plugin.Logger.LogInfo($"[Omni EGO] Templates Loaded: Found {allEgoTemplates.Count} EGO records.");

                // 2. Target combat units via direct type access
                var unitList = ExtractAllUnits(BattleObjectManager.Instance);
                if (unitList == null || unitList.Count == 0)
                {
                    Plugin.Logger.LogWarning("[Omni EGO] Unit Scan: No active units found yet in this frame.");
                    return;
                }

                Plugin.Logger.LogInfo($"[Omni EGO] Success! Found {unitList.Count} active combatants. Processing passives...");

                foreach (BattleUnitModel unit in unitList)
                {
                    if (unit == null) continue;

                    try
                    {
                        if (unit.Faction != UNIT_FACTION.PLAYER) continue;
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogError($"[Omni EGO] Faction check failed: {ex.Message}. Falling back to CharacterID check.");
                        try
                        {
                            if (unit.GetCharacterID() <= 0) continue;
                        }
                        catch (Exception innerEx)
                        {
                            Plugin.Logger.LogError($"[Omni EGO] CharacterID fallback check failed: {innerEx.Message}. Skipping unit.");
                            continue;
                        }
                    }

                    int currentSinnerId = -1;
                    try
                    {
                        currentSinnerId = unit.GetCharacterID();
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogError($"[Omni EGO] Failed to get CharacterID: {ex.Message}");
                        continue;
                    }

                    string sinnerName = "Sinner";
                    try
                    {
                        sinnerName = unit.GetName();
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogError($"[Omni EGO] Failed to get unit name for ID {currentSinnerId}: {ex.Message}");
                    }

                    bool injectedAny = false;

                    foreach (EgoStaticData egoData in allEgoTemplates)
                    {
                        if (egoData == null || egoData.characterId != currentSinnerId) continue;

                        // Base Passives
                        if (egoData.PassiveList != null)
                        {
                            foreach (var passiveId in ConvertIntList(egoData.PassiveList))
                            {
                                if (passiveId <= 0 || unit.HasPassive(passiveId)) continue;
                                Plugin.Logger.LogInfo($"[Omni EGO] >>> Injecting [{sinnerName}] Base Passive ID: {passiveId}");
                                unit.AddPassive(passiveId);
                                injectedAny = true;
                            }
                        }

                        // Awakening Passives
                        if (egoData.awakeningPassiveList != null)
                        {
                            foreach (var passiveId in ConvertIntList(egoData.awakeningPassiveList))
                            {
                                if (passiveId <= 0 || unit.HasPassive(passiveId)) continue;
                                Plugin.Logger.LogInfo($"[Omni EGO] >>> Injecting [{sinnerName}] Awakening Passive ID: {passiveId}");
                                unit.AddPassive(passiveId);
                                injectedAny = true;
                            }
                        }
                    }

                    if (injectedAny)
                    {
                        try
                        {
                            unit.UpdatePassiveState();
                            Plugin.Logger.LogInfo($"[Omni EGO] Passive state successfully updated for {sinnerName}!");
                        }
                        catch (Exception ex)
                        {
                            Plugin.Logger.LogError($"[Omni EGO] Note: Passive UI refresh deferred ({ex.Message})");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO Execution Error]: {ex}");
            }
        }

        private static List<EgoStaticData> ExtractAllEgoTemplates(EgoStaticDataList container)
        {
            var masterList = new List<EgoStaticData>();
            if (container == null) return masterList;

            try
            {
                // Direct IL2CPP Interop Access
                // NOTE: If your diagnostic script showed a field like '_list' or 'list' instead of a method, 
                // change this to: var il2cppList = container._list;
                var il2cppList = container.GetList();

                if (il2cppList != null)
                {
                    // Standard indexed for-loop to safely unravel Il2CppSystem.Collections.Generic.List<T>
                    for (int i = 0; i < il2cppList.Count; i++)
                    {
                        var item = il2cppList[i];
                        if (item != null) masterList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error extracting EGO templates via GetList(): {ex}");
            }

            return masterList;
        }

        private static List<BattleUnitModel> ExtractAllUnits(BattleObjectManager container)
        {
            var masterList = new List<BattleUnitModel>();
            if (container == null) return masterList;

            try
            {
                // Direct IL2CPP Interop Access
                var il2cppList = container.GetList();

                if (il2cppList != null)
                {
                    // Standard indexed for-loop to safely unravel Il2CppSystem.Collections.Generic.List<T>
                    for (int i = 0; i < il2cppList.Count; i++)
                    {
                        var unit = il2cppList[i];
                        if (unit != null) masterList.Add(unit);
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error extracting units via GetList(): {ex}");
            }

            return masterList;
        }

        private static List<int> ConvertIntList(Il2CppSystem.Collections.Generic.List<int> il2cppList)
        {
            var nativeList = new List<int>();
            if (il2cppList == null) return nativeList;

            try
            {
                // Standard indexed for-loop to safely unravel Il2CppSystem.Collections.Generic.List<T>
                for (int i = 0; i < il2cppList.Count; i++)
                {
                    nativeList.Add(il2cppList[i]);
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error converting IL2CPP int list to native C# list: {ex}");
            }

            return nativeList;
        }
    }
}