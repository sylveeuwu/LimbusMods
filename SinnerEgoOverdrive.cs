using BepInEx;
using BepInEx.IL2CPP;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime;
using System;

namespace SinnerEgoOverdrive
{
    // This tells Lethe the ID, Name, and Version of your mod
    [BepInPlugin("com.filip.egoverdrive", "Sinner EGO Overdrive", "1.0.0")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            // This line tells Harmony to look through this file and apply our code injections
            Harmony.CreateAndPatchAll(typeof(EgoPassivePatch));

            Log.LogInfo("Sinner EGO Overdrive has successfully loaded!");
        }
    }
    [HarmonyPatch]
    public static class EgoPassivePatch
    {
        [HarmonyPatch(typeof(StageController), nameof(StageController.StartRound))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void PostfixStartRound()
        {
            try
            {
                var unitList = BattleObjectManager.Instance.GetAliveList(false, UNIT_FACTION.PLAYER);
                if (unitList == null) return;

                foreach (BattleUnitModel unit in unitList)
                {
                    if (unit == null) continue;

                    string sinnerName = "Unknown Sinner";
                    try { sinnerName = unit.GetName(); } catch { }

                    var egoList = unit.GetEgoModelList();
                    if (egoList == null) continue;

                    bool injectedAny = false;

                    foreach (var ego in egoList)
                    {
                        if (ego == null) continue;

                        var passiveIdList = ego.GetPassiveIdList();
                        if (passiveIdList == null) continue;

                        foreach (var passiveId in passiveIdList)
                        {
                            // Check if the unit already has it to prevent infinite stacking every round
                            if (unit.HasPassive(passiveId)) continue;

                            Console.WriteLine($"[EGO Overdrive] Hard-injecting passive ID: {passiveId} to {sinnerName}'s base passive pool.");

                            // Treat the EGO passive like a permanent ID passive
                            unit.AddPassive(passiveId);
                            injectedAny = true;
                        }
                    }

                    // If we added new passives this round, force the engine to wake up, 
                    // recalculate conditions (like resonance/sin requirements), and update UI icons.
                    if (injectedAny)
                    {
                        try
                        {
                            unit.UpdatePassiveState();
                            Console.WriteLine($"[EGO Overdrive] Successfully refreshed passive state for {sinnerName}.");
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EGO Overdrive Round Error]: {ex.Message}");
            }
        }
    }
}