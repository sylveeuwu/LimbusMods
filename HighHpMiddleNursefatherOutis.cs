#nullable disable
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace MiddleNursefatherOutisMod
{
    [BepInPlugin("com.limbuscompany.middleoutis", "Middle Nursefather Outis Buff", "1.0.0")]
    public class MiddleOutisPlugin : BepInEx.Unity.IL2CPP.BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;

            var harmony = new Harmony("com.limbuscompany.middleoutis");
            harmony.PatchAll(); // Automatically finds all HarmonyPatch attributes

            Log.LogInfo("[Middle Outis Mod] Plugin Loaded and Patches Applied!");
        }
    }

    // =========================================================================================
    // PATCH 1: Dynamically increase Max HP by patching the internal adder getter.
    // This bypasses the read-only MaxHp property entirely.
    // =========================================================================================
    [HarmonyPatch(typeof(BattleUnitModel), "GetMaxHpAdder")]
    public static class BattleUnitModel_GetMaxHpAdder_Patch
    {
        public static void Postfix(BattleUnitModel __instance, ref int __result)
        {
            if (__instance == null || __instance.Pointer == IntPtr.Zero) return;

            // If this is Middle Outis, dynamically add 1500 to her Max HP calculation.
            if (IdentityChecker.IsMiddleNursefatherOutis(__instance))
            {
                __result += 1500;
            }
        }
    }

    // =========================================================================================
    // PATCH 2: Trigger a one-time Current HP heal at the start of the round.
    // =========================================================================================
    [HarmonyPatch(typeof(StageController), "StartRound")]
    public static class StageController_StartRound_Patch
    {
        // Cache to ensure Outis only gets the Current HP heal once per battle
        private static readonly HashSet<IntPtr> _buffedUnits = new HashSet<IntPtr>();

        public static void Postfix()
        {
            MiddleOutisPlugin.LogSource.LogInfo("[Middle Outis Mod] StageController.StartRound triggered! Scanning active combatants...");

            object modelList = null;

            try
            {
                modelList = BattleObjectManager.Instance.GetModelList();
            }
            catch (Exception) { /* Fallback to reflection below */ }

            if (modelList == null)
            {
                try
                {
                    var bomType = typeof(BattleObjectManager);
                    var flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase | BindingFlags.FlattenHierarchy;

                    var instanceProp = bomType.GetProperty("Instance", flags);
                    var instanceField = bomType.GetField("Instance", flags);
                    var bomInstance = instanceProp?.GetValue(null) ?? instanceField?.GetValue(null);

                    if (bomInstance != null)
                    {
                        var methods = bomType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        foreach (var method in methods)
                        {
                            string mName = method.Name.ToLower();
                            if ((mName == "getmodellist" || mName == "getlist" || mName == "getgeburaselectableunitlist")
                                && method.GetParameters().Length == 0)
                            {
                                modelList = method.Invoke(bomInstance, null);
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MiddleOutisPlugin.LogSource.LogError($"[Middle Outis Mod] Error during StartRound reflection scan: {ex.Message}");
                }
            }

            if (modelList != null)
            {
                var snapshot = new List<BattleUnitModel>();

                if (modelList is IEnumerable enumerableList)
                {
                    foreach (var obj in enumerableList)
                    {
                        if (obj is BattleUnitModel unit) snapshot.Add(unit);
                    }
                }
                else
                {
                    ProcessIl2CppList(modelList, snapshot);
                }

                foreach (var unit in snapshot)
                {
                    ProcessUnit(unit);
                }
            }
        }

        private static void ProcessIl2CppList(object listObj, List<BattleUnitModel> snapshot)
        {
            if (listObj == null) return;
            try
            {
                var listType = listObj.GetType();
                var countProp = listType.GetProperty("Count");
                var itemProp = listType.GetProperty("Item");

                if (countProp != null && itemProp != null)
                {
                    int count = (int)countProp.GetValue(listObj);
                    for (int i = 0; i < count; i++)
                    {
                        var unitObj = itemProp.GetValue(listObj, new object[] { i });
                        if (unitObj is BattleUnitModel unit)
                        {
                            snapshot.Add(unit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MiddleOutisPlugin.LogSource.LogError($"[Middle Outis Mod] Error processing IL2CPP list: {ex.Message}");
            }
        }

        private static void ProcessUnit(BattleUnitModel unit)
        {
            if (unit == null || unit.Pointer == IntPtr.Zero) return;

            if (IdentityChecker.IsMiddleNursefatherOutis(unit))
            {
                if (!_buffedUnits.Contains(unit.Pointer))
                {
                    MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Outis 11115 Detected on pointer {unit.Pointer}! Applying Current HP Heal...");

                    // Max HP is already handled by GetMaxHpAdder patch. We just need to heal current HP.
                    bool success = NativeModifier.ApplyCurrentHpHeal(unit, 1500);

                    if (success)
                    {
                        MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Successfully healed Outis Current HP on {unit.Pointer}");
                        _buffedUnits.Add(unit.Pointer);
                    }
                    else
                    {
                        MiddleOutisPlugin.LogSource.LogWarning($"[Middle Outis Mod] Failed to heal Current HP natively on {unit.Pointer}.");
                    }
                }
            }
        }
    }

    /// =========================================================================================
    // NATIVE MODIFIER: Updated to handle specific RecoverHp signatures and ref parameters
    // =========================================================================================
    public static class NativeModifier
    {
        private static readonly HashSet<Type> _dumpedTypes = new HashSet<Type>();

        public static bool ApplyCurrentHpHeal(BattleUnitModel unit, int amount)
        {
            if (unit == null) return false;

            bool hpSuccess = false;
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.IgnoreCase;
            Type type = unit.GetType();

            // 1. Try Exact Signature: RecoverHp(Int32 amount, BATTLE_EVENT_TIMING timing, ref Int32 recoveredAmount)
            try
            {
                MethodInfo recoverMethod = null;
                foreach (var method in type.GetMethods(flags))
                {
                    if (method.Name.Equals("RecoverHp", StringComparison.OrdinalIgnoreCase) && method.GetParameters().Length == 3)
                    {
                        recoverMethod = method;
                        break;
                    }
                }

                if (recoverMethod != null)
                {
                    // BATTLE_EVENT_TIMING.NONE is usually 0. 
                    // The 3rd parameter is a ref Int32, which reflection handles by updating the array element.
                    object[] args = new object[] { amount, 0, 0 };
                    recoverMethod.Invoke(unit, args);
                    hpSuccess = true;
                    MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Successfully invoked RecoverHp(3 args) on {unit.Pointer}");
                }
            }
            catch (Exception ex)
            {
                MiddleOutisPlugin.LogSource.LogWarning($"[Middle Outis Mod] Failed to invoke RecoverHp(3 args): {ex.Message}");
            }

            // 2. Try Exact Signature Fallback: RecoverFullHp()
            if (!hpSuccess)
            {
                try
                {
                    var fullHpMethod = type.GetMethod("RecoverFullHp", flags);
                    if (fullHpMethod != null && fullHpMethod.GetParameters().Length == 0)
                    {
                        fullHpMethod.Invoke(unit, null);
                        hpSuccess = true;
                        MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Successfully invoked RecoverFullHp() on {unit.Pointer}");
                    }
                }
                catch (Exception ex)
                {
                    MiddleOutisPlugin.LogSource.LogWarning($"[Middle Outis Mod] Failed to invoke RecoverFullHp(): {ex.Message}");
                }
            }

            // 3. Try Generic 1-Parameter Methods (Legacy fallback for AddHp, SetHp, etc.)
            if (!hpSuccess)
            {
                var methodNames = new[] { "Heal", "AddHp", "AddHP", "SetHp", "SetHP" };
                foreach (var mName in methodNames)
                {
                    if (TryInvokeNumericMethod(unit, mName, amount, flags))
                    {
                        hpSuccess = true;
                        MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Successfully invoked 1-param method {mName} on {unit.Pointer}");
                        break;
                    }
                }
            }

            // 4. Try Backing Fields directly (Bypasses CanWrite: False properties)
            if (!hpSuccess)
            {
                var hpFields = new[] { "_hp", "hp", "_currentHp", "currentHp" };
                foreach (var name in hpFields)
                {
                    if (TryModifyNumericField(unit, name, amount, flags))
                    {
                        hpSuccess = true;
                        MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] Successfully modified backing field {name} on {unit.Pointer}");
                        break;
                    }
                }
            }

            // 5. Try Nested Stat Objects (Limbus often hides HP in a StatModel or HpModel)
            if (!hpSuccess)
            {
                object statObj = null;
                var statObjectNames = new[] { "_stat", "stat", "statModel", "_statModel", "hpModel", "_hpModel" };

                foreach (var sName in statObjectNames)
                {
                    statObj = GetMemberValue(unit, sName, flags);
                    if (statObj != null && statObj.GetType().IsClass && statObj.GetType() != typeof(string))
                    {
                        break; // Found a potential stat sub-object
                    }
                    statObj = null;
                }

                if (statObj != null)
                {
                    var statMethods = new[] { "RecoverHP", "Add", "AddHp" };
                    foreach (var mName in statMethods)
                    {
                        if (TryInvokeNumericMethod(statObj, mName, amount, flags))
                        {
                            hpSuccess = true;
                            break;
                        }
                    }

                    if (!hpSuccess)
                    {
                        var statHpFields = new[] { "_hp", "hp", "value", "_value" };
                        foreach (var name in statHpFields)
                        {
                            if (TryModifyNumericField(statObj, name, amount, flags))
                            {
                                hpSuccess = true;
                                break;
                            }
                        }
                    }
                }
            }

            // 6. Diagnostic Dump if completely failed
            if (!hpSuccess)
            {
                DumpHpDiagnostics(unit);
            }

            return hpSuccess;
        }

        /// <summary>
        /// Explicitly targets Fields to bypass Property CanWrite restrictions.
        /// </summary>
        private static bool TryModifyNumericField(object target, string name, int amount, BindingFlags flags)
        {
            if (target == null) return false;
            Type type = target.GetType();

            try
            {
                var field = type.GetField(name, flags);
                if (field != null)
                {
                    object val = field.GetValue(target);
                    if (val is int iVal) { field.SetValue(target, iVal + amount); return true; }
                    if (val is float fVal) { field.SetValue(target, fVal + amount); return true; }
                }
            }
            catch { }

            return false;
        }

        private static bool TryInvokeNumericMethod(object target, string name, int amount, BindingFlags flags)
        {
            if (target == null) return false;
            Type type = target.GetType();

            try
            {
                var method = type.GetMethod(name, flags);
                if (method != null)
                {
                    var parameters = method.GetParameters();
                    if (parameters.Length == 1)
                    {
                        if (parameters[0].ParameterType == typeof(int))
                        {
                            method.Invoke(target, new object[] { amount });
                            return true;
                        }
                        if (parameters[0].ParameterType == typeof(float))
                        {
                            method.Invoke(target, new object[] { (float)amount });
                            return true;
                        }
                    }
                }
            }
            catch { }

            return false;
        }

        private static object GetMemberValue(object obj, string name, BindingFlags flags)
        {
            if (obj == null) return null;
            Type type = obj.GetType();
            try
            {
                var prop = type.GetProperty(name, flags);
                if (prop != null) return prop.GetValue(obj);

                var field = type.GetField(name, flags);
                if (field != null) return field.GetValue(obj);
            }
            catch { }
            return null;
        }

        private static void DumpHpDiagnostics(object unit)
        {
            Type unitType = unit.GetType();
            if (_dumpedTypes.Add(unitType))
            {
                MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] --- HP DIAGNOSTIC DUMP FOR {unitType.Name} ---");
                var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

                foreach (var field in unitType.GetFields(flags))
                {
                    if (IsHpRelated(field.Name))
                        MiddleOutisPlugin.LogSource.LogInfo($"  [Field] {field.FieldType.Name} {field.Name}");
                }
                foreach (var method in unitType.GetMethods(flags))
                {
                    if (IsHpRelated(method.Name))
                    {
                        var paramStrings = new List<string>();
                        foreach (var p in method.GetParameters()) paramStrings.Add(p.ParameterType.Name);
                        MiddleOutisPlugin.LogSource.LogInfo($"  [Method] {method.ReturnType.Name} {method.Name}({string.Join(", ", paramStrings)})");
                    }
                }
                MiddleOutisPlugin.LogSource.LogInfo($"[Middle Outis Mod] --- END DUMP ---");
            }
        }

        private static bool IsHpRelated(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            string lower = name.ToLower();
            return lower.Contains("hp") || lower.Contains("stat") || lower.Contains("heal") || lower.Contains("recover");
        }
    }

    // =========================================================================================
    // IDENTITY CHECKER: Unchanged, works perfectly.
    // =========================================================================================
    public static class IdentityChecker
    {
        private static readonly Dictionary<IntPtr, bool> _identityCache = new Dictionary<IntPtr, bool>();

        public static bool IsMiddleNursefatherOutis(BattleUnitModel unit)
        {
            if (unit == null || unit.Pointer == IntPtr.Zero) return false;

            if (_identityCache.TryGetValue(unit.Pointer, out bool isOutis))
            {
                return isOutis;
            }

            try
            {
                var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.IgnoreCase;

                var idCandidates = new[] { "identityID", "id", "_id", "Id", "unitID", "_unitID", "templateID", "identityId", "_identityId", "IdentityID", "IdentityId" };
                var unitDataCandidates = new[] { "UnitData", "_unitData", "unitData", "UnitDataModel", "_unitDataModel", "unitDataModel", "UnitDataInstance", "_unitDataInstance", "unitDataInstance", "data", "_data", "model", "_model" };

                object idObj = GetMemberValue(unit, idCandidates, flags);

                if (idObj == null)
                {
                    object unitDataModel = GetMemberValue(unit, unitDataCandidates, flags);

                    if (unitDataModel == null)
                    {
                        object unitData = GetMemberValue(unit, unitDataCandidates, flags);
                        if (unitData == null) return false;

                        unitDataModel = GetMemberValue(unitData, new[] { "unitDataModel", "_unitDataModel", "UnitDataModel", "instance", "_instance" }, flags);
                        if (unitDataModel == null) return false;
                    }

                    idObj = GetMemberValue(unitDataModel, idCandidates, flags);
                }

                if (idObj == null) return false;

                string idStr = idObj.ToString();
                bool isMatch = idStr == "11115";

                _identityCache[unit.Pointer] = isMatch;
                return isMatch;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static object GetMemberValue(object obj, string[] possibleNames, BindingFlags flags)
        {
            if (obj == null) return null;
            Type type = obj.GetType();

            foreach (var name in possibleNames)
            {
                try
                {
                    var prop = type.GetProperty(name, flags);
                    if (prop != null) return prop.GetValue(obj);
                }
                catch { }

                try
                {
                    var field = type.GetField(name, flags);
                    if (field != null) return field.GetValue(obj);
                }
                catch { }

                var methodNames = new[] { name, "get_" + name, "Get" + name };
                foreach (var mName in methodNames)
                {
                    try
                    {
                        var method = type.GetMethod(mName, flags);
                        if (method != null && method.GetParameters().Length == 0)
                        {
                            return method.Invoke(obj, null);
                        }
                    }
                    catch { }
                }
            }
            return null;
        }
    }
}