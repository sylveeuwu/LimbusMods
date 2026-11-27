#nullable disable

using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using LimbusCompany.Data;

namespace SinnerEgoGlobalOverdrive
{
    [BepInPlugin("com.filip.egoverdrive.all", "Sinner EGO Ultimate Overdrive", "1.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource Logger;

        public override void Load()
        {
            Logger = Log;
            try
            {
                var harmony = Harmony.CreateAndPatchAll(typeof(EgoPassiveUltimatePatch));
                foreach (var method in harmony.GetPatchedMethods())
                {
                    string declaringTypeName = method.DeclaringType != null ? method.DeclaringType.Name : "Unknown";
                    Logger.LogInfo($"[Omni EGO] Successfully hooked into: {declaringTypeName}.{method.Name}");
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

                var allEgoTemplates = ExtractAllEgoTemplates(dataContainer);
                if (allEgoTemplates == null || allEgoTemplates.Count == 0)
                {
                    Plugin.Logger.LogWarning("[Omni EGO] Cancelled: No EGO templates extracted from game files.");
                    return;
                }

                Plugin.Logger.LogInfo($"[Omni EGO] Templates Loaded: Found {allEgoTemplates.Count} EGO records.");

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
                // Scan properties to find the List or Dictionary holding EgoStaticData
                var properties = typeof(EgoStaticDataList).GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (var prop in properties)
                {
                    try
                    {
                        var val = prop.GetValue(container);
                        if (val == null) continue;

                        // 1. Check if it's a List<EgoStaticData>
                        if (val is Il2CppSystem.Collections.Generic.List<EgoStaticData> list)
                        {
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (list[i] != null) masterList.Add(list[i]);
                            }
                            if (masterList.Count > 0)
                            {
                                Plugin.Logger.LogInfo($"[Omni EGO] Extracted EGO templates via property: {prop.Name} (List)");
                                return masterList;
                            }
                        }
                        // 2. Check if it's a Dictionary<int, EgoStaticData>
                        else if (val is Il2CppSystem.Collections.Generic.Dictionary<int, EgoStaticData> dictInt)
                        {
                            var enumerator = dictInt.Values.GetEnumerator();
                            while (enumerator.MoveNext())
                            {
                                if (enumerator.Current != null) masterList.Add(enumerator.Current);
                            }
                            if (masterList.Count > 0)
                            {
                                Plugin.Logger.LogInfo($"[Omni EGO] Extracted EGO templates via property: {prop.Name} (Dictionary<int>)");
                                return masterList;
                            }
                        }
                        // 3. Check if it's a Dictionary<string, EgoStaticData>
                        else if (val is Il2CppSystem.Collections.Generic.Dictionary<string, EgoStaticData> dictStr)
                        {
                            var enumerator = dictStr.Values.GetEnumerator();
                            while (enumerator.MoveNext())
                            {
                                if (enumerator.Current != null) masterList.Add(enumerator.Current);
                            }
                            if (masterList.Count > 0)
                            {
                                Plugin.Logger.LogInfo($"[Omni EGO] Extracted EGO templates via property: {prop.Name} (Dictionary<string>)");
                                return masterList;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogWarning($"[Omni EGO] Failed to read EgoStaticDataList property '{prop.Name}': {ex.Message}");
                    }
                }

                Plugin.Logger.LogError("[Omni EGO] Could not find any valid List or Dictionary of EgoStaticData in EgoStaticDataList.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error extracting EGO templates: {ex}");
            }

            return masterList;
        }

        private static List<BattleUnitModel> ExtractAllUnits(BattleObjectManager container)
        {
            var masterList = new List<BattleUnitModel>();
            if (container == null) return masterList;

            try
            {
                var type = typeof(BattleObjectManager);

                // 1. Scan methods for one that returns List<BattleUnitModel> (e.g., GetList, GetAliveList)
                var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (var method in methods)
                {
                    if (method.GetParameters().Length == 0 && method.ReturnType == typeof(Il2CppSystem.Collections.Generic.List<BattleUnitModel>))
                    {
                        try
                        {
                            var list = method.Invoke(container, null) as Il2CppSystem.Collections.Generic.List<BattleUnitModel>;
                            if (list != null && list.Count > 0)
                            {
                                for (int i = 0; i < list.Count; i++)
                                {
                                    if (list[i] != null) masterList.Add(list[i]);
                                }
                                Plugin.Logger.LogInfo($"[Omni EGO] Extracted units via method: {method.Name}");
                                return masterList;
                            }
                        }
                        catch (Exception ex)
                        {
                            Plugin.Logger.LogWarning($"[Omni EGO] Failed to invoke BattleObjectManager method '{method.Name}': {ex.Message}");
                        }
                    }
                }

                // 2. Fallback: Scan properties for a List<BattleUnitModel>
                var properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (var prop in properties)
                {
                    try
                    {
                        var val = prop.GetValue(container);
                        if (val is Il2CppSystem.Collections.Generic.List<BattleUnitModel> list && list.Count > 0)
                        {
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (list[i] != null) masterList.Add(list[i]);
                            }
                            Plugin.Logger.LogInfo($"[Omni EGO] Extracted units via property: {prop.Name}");
                            return masterList;
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogWarning($"[Omni EGO] Failed to read BattleObjectManager property '{prop.Name}': {ex.Message}");
                    }
                }

                Plugin.Logger.LogError("[Omni EGO] Could not find any valid List of BattleUnitModel in BattleObjectManager.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error extracting units: {ex}");
            }

            return masterList;
        }

        private static List<int> ConvertIntList(Il2CppSystem.Collections.Generic.List<int> il2cppList)
        {
            var nativeList = new List<int>();
            if (il2cppList == null) return nativeList;

            try
            {
                for (int i = 0; i < il2cppList.Count; i++)
                {
                    nativeList.Add(il2cppList[i]);
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"[Omni EGO] Error converting IL2CPP int list: {ex}");
            }

            return nativeList;
        }
    }
}