#nullable disable
/// Shin
// Class: BuffAbility_ShinEffect : BuffAbility_ActivateBuffEffectSkin
// Wrap everything inside a dummy class wrapper

using NewWinRate;
using SimpleJSON;
using System.Runtime.InteropServices;
using UnityEngine;

/// Shin
/// Shin
public class BuffAbility_ShinEffect
{
    public string _EFFECT_NAME;

    // Use empty brackets { } instead of a semicolon ;
    // (Removed 'override' keyword so it doesn't look for a parent class)
    public void RightAfterGettingBuff(
        BattleUnitModel unit,
        int gettingNewStack,
        int activeRound,
        ABILITY_SOURCE_TYPE abilitySrcType,
        BATTLE_EVENT_TIMING timing,
        BattleActionModel actionOrNull,
        BuffInfo info,
        int overStack,
        int overTurn)
    {
        // Reference stub
    }
}

// Dante Ability: Ira Durante (Reinforce One Personality)
public class DanteAbility_ReinforceOnePersonality
{
    public bool _isActivated;

    public static bool IsSelectableUnit(BattleUnitModel unit) { return default; }
    public void ActivateDanteAbility() { }
    public void OnSelectTargetUnit(BattleUnitModel unit) { }
    public bool IsActivatedStatus() { return default; }
    public void DeactivateDanteAbility() { }
    public void UnassignOnSelectPersonalityAction() { }
}

// Base Class: DanteAbility
public class DanteAbility
{
    public BuffReferenceData _data;

    public virtual void Init(string abilityName) { }
    public virtual void ActivateDanteAbility() { }
    public virtual bool IsActivatedStatus() { return default; }
    public virtual void DeactivateDanteAbility() { }
    public virtual void OnRoundStartAfterEvent() { }
    public virtual void OnEquipEgo(BattleEgoModel ego) { }
    public virtual void OnRoundEnd(BattleUnitModel unit) { }
    public virtual void OnRoundEnd() { }
    public virtual bool IsEgoSkillFree() { return default; }
    public virtual bool IsSinActionEffected(SinActionModel sinAction) { return default; }
    public virtual bool CheckDeactivationCondition(BattleEgoModel ego) { return default; }
    public virtual bool CheckDeactivationCondition(BattleUnitModel unit) { return default; }
    public virtual void OnSelectTargetUnit(BattleUnitModel unit) { }
}

// DanteAbilityManager
public class DanteAbilityManager : Il2CppSystem.Object
{
    public Dictionary<SEPIRA, Dictionary<int, DanteAbilityModel>> _map;
    public ObscuredInt _sRemainedCount;
    public List<int> _sUsedList;
    public List<int> _bUsedList;

    public virtual void Init(STAGE_TYPE stageType) { }
    public virtual void CreateDanteAbilityModel(int id, DanteAbilityUsedLogFormat usedLog = null, int bonusCount = 0) { }
    public virtual List<DanteAbilityModel> GetDanteAbilities() { return default; }
    public virtual bool HasDanteAbility() { return default; }
    public virtual int GetRemainedCount(bool isTotal = true) { return default; }
    public virtual bool UseCount(DanteAbilityModel model, out DanteAbilityModel.COST_TYPE costType) { costType = default; return default; }
    public virtual List<DanteAbilityUsedLogFormat> GetUsedLog() { return default; }
    public virtual List<SEPIRA> GetSepiras() { return default; }
    public virtual bool IsSinActionEffected(SEPIRA level, SinActionModel sinAction) { return default; }
    public virtual bool CanUseAbility() { return default; }
    public virtual List<DanteAbilityModel> GetDanteModels(SEPIRA level) { return default; }
    public virtual void ActivateDanteAbility(SEPIRA level, int id) { }
    public virtual bool IsEgoSkillFree() { return default; }
    public virtual void OnEquipEgo(BattleEgoModel ego) { }
    public virtual void OnUnEquipEgo(BattleEgoModel ego) { }
    public virtual void OnRoundStartAfterEvent() { }
    public virtual void OnRoundEnd(BattleUnitModel unit) { }
    public virtual void OnRoundEnd() { }
    public virtual void DeactivateDanteAbility(DanteAbilityModel abilityModel) { }
    public virtual void ReturnCost(DanteAbilityModel.COST_TYPE returnCost) { }
    public virtual int GetSUsedAbilityID() { return default; }
    public virtual void RandomizeCryptoKey() { }
}

// BattleUnitModel
{
    // 1. Faction, team, side, or unit type identification
public int _instanceID { get; set; }
public int _originID { get; set; }
public int _participateOrder { get; set; }
public UNIT_POSITION _position { get; set; }
public Il2CppSystem.Nullable<bool> _isAbnormalityOrPart { get; set; }
public int _deadAllyCount { get; set; }

public int PARTICIPATE_ORDER { get; }
public UNIT_POSITION Position { get; }
public bool IsAbnormalityOrPart { get; }
public int deadAllyCount { get; }

public bool IsSkinUnit() { return default; }
public int GetOriginUnitID() { return default; }
public int GetDefaultUnitIDAbnormalityFirst() { return default; }
public int GetInstanceIDAbnormlaityFirst() { return default; }
public bool IsParticipateNumber(int checkNum) { return default; }
public bool IsAlly(BattleUnitModel model) { return default; }
public bool IsAllyButNotAssistance(BattleUnitModel model) { return default; }
public bool IsOpponent(BattleUnitModel model) { return default; }
public bool IsFactionAlsoNotAssistance(UNIT_FACTION faction) { return default; }
public bool IsPosition(UNIT_POSITION position) { return default; }
public UNIT_FACTION GetOpponentFaction() { return default; }
public bool IncludedSameAssociation(BattleUnitModel other) { return default; }
public bool HasUnitKeyword(UNIT_KEYWORD keyword) { return default; }


// 2. Ally, targetability, or enemy check methods
public float _targetingRandomValue { get; set; }

public bool IsTargetable(BattleUnitModel attacker) { return default; }
public bool IsUncontrollable() { return default; }
public bool CanBeChangedTarget(BattleActionModel action) { return default; }
public bool CanTeamKill(BattleActionModel action) { return default; }
public bool CanDealTarget(BattleActionModel action, BattleUnitModel target, CoinModel coin) { return default; }
public int GetAttackSkillCountTargetingThis() { return default; }
public int GetEnemyAttackSkillCountTargetingThis() { return default; }
public List<BattleUnitModel> GetEnemyListTargetingThisByAttack() { return default; }
public List<BattleActionModel> GetActionListTargetingThis() { return default; }
public List<BattleUnitModel> GetEnemyListTargetingThisByAnySkill() { return default; }
public List<BattleUnitModel> GetEnemyListMainTargetingThisByAnySkill() { return default; }
public int GetDefaultAggro() { return default; }
public int GetAggroAdder(SinActionModel sinaction) { return default; }
public int GetMaxAggro() { return default; }
public int GetTotalAggro() { return default; }


// 3. Unit status / state getters
public CharacterState _state { get; set; }
public Il2CppSystem.Nullable<bool> _isDeadThisTurn { get; set; }
public bool _wasErodePrevTurn { get; set; }
public bool _wasDefaultEgoPanic { get; set; }
public bool _isErodeThisTurn { get; set; }
public bool _isDefaultEgoPanic { get; set; }
public bool _isErosionReservatedNextCheck { get; set; }
public PANIC_TYPE _defaultPanicType { get; set; }
public PANIC_TYPE _cachedPanicType { get; set; }

public CharacterState GetState() { return default; }
public bool IsAliveOnBattleField() { return default; }
public bool IsDead() { return default; }
public bool IsDeadThisTurn() { return default; }
public bool IsFakeDead() { return default; }
public bool IsOnBattleField() { return default; }
public bool IsDisappeared() { return default; }
public bool IsRetreated() { return default; }
public bool IsActionable() { return default; }
public bool IsActionable(BattleActionModel action) { return default; }
public bool HasFakeDead() { return default; }
public bool CheckImmortal(BattleUnitModel attackerOrNull, BATTLE_EVENT_TIMING timing, int newHp, bool isInstantDeath, BUFF_UNIQUE_KEYWORD dmgBuff = BUFF_UNIQUE_KEYWORD.None, BattleActionModel actionOrNull = null) { return default; }
public bool CheckImmortalOtherUnit(int newHp, bool isInstantDeath, out BattleUnitModel immortalActivator, BUFF_UNIQUE_KEYWORD dmgBuff = BUFF_UNIQUE_KEYWORD.None) { return default; }
public bool CheckImmortalOtherUnit(BattleUnitModel checkTarget, int newHp, bool isInstantDeath, BUFF_UNIQUE_KEYWORD buf) { return default; }
public bool IsMaxHpImmortal(int newMaxHp) { return default; }
public bool IsProtectedState() { return default; }
public bool IsRun() { return default; }
public bool CheckIfTurnToCorpesOnDie() { return default; }
public bool CheckActivatedState() { return default; }
public bool IsLowMorale() { return default; }
public bool IsPanic() { return default; }
public bool IgnorePanic() { return default; }
public bool CanRecoverLowMoraleState() { return default; }
public bool CanRecoverPanicState() { return default; }
public bool CanBeErodedUnit() { return default; }
public bool WasDefaultEgoPanicPrevTurn() { return default; }
public bool WasErodedOrPanicPrevTurn() { return default; }
public bool WasErodedPrevTurn() { return default; }
public bool IsErodedOrPanicThisTurn() { return default; }
public bool IsErodedThisTurn() { return default; }
public bool IsDefaultEgoPanicThisTurn() { return default; }
public bool IsErosionReservatedNextCheck() { return default; }
public bool IsBreak() { return default; }
public bool IsForcelyBreak() { return default; }
public bool IsNextTurnBreak() { return default; }
public int GetCurrentBrokenLevel() { return default; }
public bool IsDamagedThisRound() { return default; }
public bool IsRealHpDamagedThisRound() { return default; }
public bool IsDamagedPrevRound() { return default; }
public bool IsAttackDamagedThisRound() { return default; }
public bool HasShield() { return default; }
public int GetShield() { return default; }
public bool HasMp() { return default; }
public PANIC_TYPE GetPanicType(out BUFF_UNIQUE_KEYWORD keyword) { return default; }

// Constants & Static Fields
public static int _CORRECTION_FOR_SPEED { get; set; }
public static float _BREAK_ATK_DMG_SCALE { get; set; }
public static float _BREAK_ATK_DMG_ADDER_SCALE { get; set; }
public static int _MIN_SPEED { get; set; }
public static float _ATK_RESIST_MIN { get; set; }
public static float _ATK_RESIST_MAX { get; set; }
public static float _ATTRIBUTE_RESIST_MIN { get; set; }
public static float _ATTRIBUTE_RESIST_MAX { get; set; }
public static float _ATTRIUTE_RESIST_EGO_PANIC { get; set; }
public static Dictionary<string, Il2CppSystem.Type> _slotWeightTypesDictionary { get; set; }
public static float _MIN_DAMAGE_CORRECTION { get; set; }
public static float _DMG_SCALE_BY_DUEL_CNT { get; set; }
public static int _DEF_CORRECTION { get; set; }
public static int _PANIC_CONDITION { get; set; }
public static float _DMG_RATIO_ON_CRITICAL { get; set; }
#endregion

// Instance Fields
public List<SlotWeightCondition> _slotWeightList { get; set; }
public int _defaultPhaseID { get; set; }
public PassiveDetail _passiveDetail { get; set; }
public BattleSystemAbilityDetail _systemAbilityDetail { get; set; }
public ActionSlotDetail _actionSlotDetail { get; set; }
public bool _doneDefenseAction { get; set; }
public bool _usedDefenseActionThisTurn { get; set; }
public Il2CppSystem.Nullable<int> _overridedDef { get; set; }
public List<BattleActionModel> _actionList { get; set; }
public List<BattleActionModel> _sortedActionList { get; set; }
public List<BattleActionModel> _doneActionThisTurnList { get; set; }
public List<BattleActionModel> _doneActionPrevTurnList { get; set; }
public Dictionary<string, int> _activatedAbilityDic { get; set; }
public int _originSpeed { get; set; }
public int _overwritedSpeed { get; set; }
public int _firstTurnSeed { get; set; }
public int _duelRank { get; set; }
public BuffDetail _buffDetail { get; set; }
public List<AbilityTriggeredData> _typoList { get; set; }
public Vector3 _formationPos { get; set; }
public string _overrideAppearanceID { get; set; }
public int _originViewID { get; set; }
public EgoAndErosionState _erosionData { get; set; }
public BUFF_UNIQUE_KEYWORD _cachedPanicTypeBuff { get; set; }
public int _lowMoraleCondition { get; set; }
public int _panicCondition { get; set; }
public List<UnitSinModel> _discardedSinThisTurnList { get; set; }
public List<UnitSinModel> _discardedSinPrevTurnList { get; set; }
public ConcentratedAttackData _concentratedAttackData { get; set; }
public ResistDetail _resistDetail { get; set; }
public MentalDetail _mentalDetail { get; set; }
public ChangeStat _changeStat { get; set; }
public float _hpRetentionRatio { get; set; }
public bool _progressOnChangingHpRetentionRatio { get; set; }
public int _prevTurnMpOnCmdPhase { get; set; }
public int _thisTurnMpOnCmdPhase { get; set; }
public int _prevTurnHpOnCmdPhase { get; set; }
public int _thisTurnHpOnCmdPhase { get; set; }
public int _prevTurnIntSpeedOnCmdPhase { get; set; }
public int _thisTurnIntSpeedOnCmdPhase { get; set; }
#endregion

// Properties
public override int InstanceID { get; }
public DungeonAbilityDetail_Battle _EgoGiftDetail { get; }
public List<UnitScriptBase> UnitScripts { get; }
public Vector3 FormationPos { get; }
public override ObscuredInt Level { get; }
public override ObscuredInt SyncLevel { get; }
public override int Hp { get; }
public override int MaxHp { get; }
public float HpRetentionRatio { get; set; }
public override int Mp { get; }
#endregion

// Initialization & Lifecycle
public BattleUnitModel(UnitDataModel dataModel, int instanceID, int firstTurnSpeed) { }
public virtual void Init(UnitDataModel unitmodel, int instanceID) { }
public override void OnCreateUnitModel() { }
public override void OnAfterCreateUnitModel() { }
public void Init_After() { }
public virtual void InitActionSlots() { }
public override void SetRandomizeCryptoKey() { }
public virtual void OnAddUnit(BATTLE_EVENT_TIMING timing) { }
public virtual void OnAddUnit_After(BATTLE_EVENT_TIMING timing) { }
public virtual void OnStageStart(BATTLE_EVENT_TIMING timing) { }
public virtual void OnWaveStart(BATTLE_EVENT_TIMING timing) { }
public virtual void OnReturnToField(int retreatTurn, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, List<OnReleaseStandByOrOnReturnData> batonPassTargetAbilities, BATTLE_EVENT_TIMING timing) { }
public virtual void OnReturnToFieldOtherUnit(BattleUnitModel returnUnit, int retreatTurn, BATTLE_EVENT_TIMING timing) { }
public virtual void OnReturnToFieldOtherUnit_DeadOrRetreated(BattleUnitModel returnUnit, int retreatTurn, BATTLE_EVENT_TIMING timing) { }
public virtual void OnReleaseStandByOtherUnit(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
public virtual void OnReleaseStandByOtherUnit_DeadOrRetreated(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
public virtual void OnReleaseStandBy(List<OnReleaseStandByOrOnReturnData> standByAbilities, BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundStart_Before() { }
public virtual void OnRoundStart() { }
public virtual void OnRoundStart_After_Event(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundStart_After_Event_DeadOrRetreated(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundStart_After_Event_Pattern(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundStart_After_RelatedSlotState(BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartRunBattle() { }
public virtual void OnBattleStart(BATTLE_EVENT_TIMING timing) { }
public virtual void OnBattleStartByBattleActionModel(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public void OnBattleEnd(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundEnd(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundEnd_Dead(BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundEnd_Disappeared(BATTLE_EVENT_TIMING timing) { }
public bool OnRoundEnd_CheckRetreat(BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { return default; }
public virtual void OnRetreat(BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { }
public virtual void OnFailRetreat(BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { }
public virtual void OnRoundEnd_After(BATTLE_EVENT_TIMING timing) { }
public void OnWaveEnd() { }
public virtual void OnStageEnd(bool onClear) { }
public virtual void Disappear(bool disappeared, BATTLE_EVENT_TIMING timing = BATTLE_EVENT_TIMING.NONE, bool withBreak = true, bool deactiveBreakSections = true, bool isClearBuff = true) { }
public void OnDisappeared(BATTLE_EVENT_TIMING timing) { }
public void OnReturnFromDisappeared(BATTLE_EVENT_TIMING timing) { }
public void SetActivate(bool active) { }
public virtual void AddInitBuffs(UnitDataModel unitmodel) { }
public void SetFormationPosition(Vector3 pos) { }
public void CheckTransformState(BATTLE_EVENT_TIMING timing) { }
public virtual void Retreat(BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { }
public bool CanRetreat() { return default; }
public virtual List<OnReleaseStandByOrOnReturnData> AffectToBatonPassUnit() { return default; }
public void ReturnToField(int retreatTurn, int copyTargetSlotCount, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, List<OnReleaseStandByOrOnReturnData> copyTargetAbilities, BATTLE_EVENT_TIMING timing) { }
public void OnAddOtherUnitModel(BattleUnitModel addedUnit, BATTLE_EVENT_TIMING timing) { }
#endregion

// Stats, Attributes & Resistances
public override float GetDefaultAttributeResistValueByType(ATTRIBUTE_TYPE type) { return default; }
public override float GetAtkResistValueByType(ATK_BEHAVIOUR type, bool checkBreak = true) { return default; }
public float GetAtkResistValue_Max(ATK_BEHAVIOUR type, float value) { return default; }
public override float GetAttributeResistValueByType(ATTRIBUTE_TYPE type) { return default; }
public virtual void SetAttributeResist(BattleEgoModel egoModel, bool isFirstSet) { }
public bool ChangeResistOnBreak() { return default; }
public bool ChangeResistOnBreak_Part(BattleUnitModel_Abnormality_Part part) { return default; }
public virtual float GetAtkResistMultiplier(ATK_BEHAVIOUR type) { return default; }
public override float GetAtkResistAdder(ATK_BEHAVIOUR type) { return default; }
public virtual Il2CppSystem.Nullable<float> OverwriteAtkResist_Default(ATK_BEHAVIOUR type) { return default; }
public virtual Il2CppSystem.Nullable<float> OverwriteAtkResist_Result(ATK_BEHAVIOUR type, float calculatedValue) { return default; }
public virtual float GetAttributeResistMultiplier(ATTRIBUTE_TYPE type) { return default; }
public override float GetAttributeResistAdder(ATTRIBUTE_TYPE type) { return default; }
public virtual Il2CppSystem.Nullable<float> OverwriteAttributeDefaultResist(ATTRIBUTE_TYPE type) { return default; }
public virtual Il2CppSystem.Nullable<float> OverwriteAttributeResist(ATTRIBUTE_TYPE type) { return default; }
public virtual Il2CppSystem.Nullable<float> OverwriteAtkResist_Max(ATK_BEHAVIOUR type, float value) { return default; }
public override int OverwriteUnitDefaultLevel() { return default; }
public override int GetUnitDefaultLevelAdder() { return default; }
public override float GetAttackMultiplier() { return default; }
public override int GetAttackAdder(SkillModel skill, BattleActionModel actionOrNull) { return default; }
public override int GetDefenseAdder() { return default; }
public override int GetUnitDefenseAdder() { return default; }
public override float GetDefenseMultiplier() { return default; }
public override int GetDefense(out int allCorrectionValue, out int effectCorrectionValue) { return default; }
public override int GetMinSpeedAdder() { return default; }
public override int GetMaxSpeedAdder() { return default; }
public override float GetMaxSpeedMultiplier() { return default; }
public override bool UseOnlyDefaultMinSpeed() { return default; }
public override bool UseOnlyDefaultMaxSpeed() { return default; }
public override Il2CppSystem.Nullable<int> OverwriteMinSpeed(int originMinSpeed) { return default; }
public override Il2CppSystem.Nullable<int> OverwriteMaxSpeed(int originMaxSpeed) { return default; }
public virtual void SetSpeed(int value, bool checkMinMax = false) { }
public void ChangeIntegerPartOfSpeed(int value, bool needCorrection = true) { }
public void SetOverwitedSpeed(int value) { }
public int GetIntegerOfPureOriginalSpeed() { return default; }
public int GetIntegerOfOverwritedSpeed() { return default; }
public int GetIntegerOfOriginSpeed() { return default; }
public int GetOriginSpeedForCompare() { return default; }
public virtual int CompareForSpeed(BattleUnitModel compare) { return default; }
public virtual int CompareForArrange(BattleUnitModel compare, Il2CppSystem.Nullable<float> middleXpoint = null) { return default; }
public virtual int CompareBySpeed(BattleUnitModel compare, bool isDescending) { return default; }
public int CompareByMaxHp(BattleUnitModel compare, bool isDescending) { return default; }
public int CompareByHpValue(BattleUnitModel compare, bool isDescending) { return default; }
public int CompareByMpValue(BattleUnitModel compare, bool isDescending) { return default; }
public virtual int CompareByBuffStack(BattleUnitModel compare, BUFF_UNIQUE_KEYWORD keyword, bool isDescending) { return default; }
public virtual int CompareByBuffTurn(BattleUnitModel compare, BUFF_UNIQUE_KEYWORD keyword, bool isDescending) { return default; }
public virtual int CompareByBuffStackAndTurnSum(BattleUnitModel compare, BUFF_UNIQUE_KEYWORD keyword, bool isDescending) { return default; }
public virtual int CompareByBuffStack(BattleUnitModel compare, BUFF_CATEGORY_KEYWORD category, bool isDescending) { return default; }
public virtual int CompareByBuffTurn(BattleUnitModel compare, BUFF_CATEGORY_KEYWORD category, bool isDescending) { return default; }
public virtual int CompareByBuffStackAndTurnSum(BattleUnitModel compare, BUFF_CATEGORY_KEYWORD category, bool isDescending) { return default; }
public int CompareByCachedRandomValue(BattleUnitModel compare) { return default; }
public virtual int CompareByRandomValue(BattleUnitModel compare, bool reverse) { return default; }
public void SetRandomSpeed() { }
public void SetMinSpeed() { }
public virtual int GetSpeedAdder() { return default; }
public virtual void RefreshSpeed() { }
public virtual bool OverwriteSpeed(int speed, out Il2CppSystem.Nullable<int> overwritedSpeed) { return default; }
public virtual bool OverwriteCorrectedSpeed(int speed, out Il2CppSystem.Nullable<int> overwritedSpeed) { return default; }
public virtual PersonalityAdderInfo GetLevelAdder() { return default; }
public int GetLevel() { return default; }
public virtual int GetStatLevelAdder() { return default; }
public override int GetMaxHpAdder() { return default; }
public override float GetMaxHpMultiplier() { return default; }
public virtual float GetDefaultMaxHpMultiplier() { return default; }
public void RecoverFullHp() { }
public int HealTargetHp(BattleActionModel actionOrNull, BattleUnitModel target, int hp, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, out int overHeal) { return default; }
public int TryRecoverHp(BattleUnitModel healerOrNull, BattleActionModel actionOrNull, int hp, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, out int overHealValue) { return default; }
public void RecoverHp(int recoverAmount, BATTLE_EVENT_TIMING timing, out int realHealedHp) { }
public void OnAfterTryTakeHpHeal(BattleUnitModel healerOrNull, BattleActionModel actionOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
public virtual bool CanRecoverHp(BattleUnitModel healerOrNull, int hp, ABILITY_SOURCE_TYPE srcType) { return default; }
public virtual int GetAbnormalityFirstSelfCurrentHp() { return default; }
public virtual float GetAbnormalityFirstSelfHpRatio() { return default; }
public virtual float GetHpHealMultiplier(BattleUnitModel target) { return default; }
public int GetTakeHpHealAdder(BattleUnitModel healerOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
public virtual float GetTakeHpHealMultiplier(BattleUnitModel healerOrNull, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
public int ChangeHp(int value, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, bool deactivePassedBreakSection = false) { return default; }
public virtual void OnChangeHp(int oldHp, int newHp, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
public override float GetHpRatio() { return default; }
public override int GetMaxMp() { return default; }
public override int GetMinMp() { return default; }
public void RecoverFullMp() { }
public int HealTargetMp(BattleUnitModel target, int mp, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { return default; }
public void OnBeforeTryTakeMpHeal(BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
public virtual int TryRecoverMp(BattleUnitModel healerOrNull, int mp, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { return default; }
public void OnAfterTryTakeMpHealOther(BattleUnitModel mpHealUnit, BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
public virtual int RecoverMp(int recoverAmount, out int realHealedMp) { return default; }
public virtual bool CanRecoverMp(BattleUnitModel healerOrNull, int mp, ABILITY_SOURCE_TYPE srcType) { return default; }
public virtual float GetTakeMpHealMultiplier(BattleUnitModel healerOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
public virtual bool ModifyMpChangeValue(int oldMp, int newMp, out int changedNewMp) { return default; }
public void SetDefaultMp() { }
public bool CanBeChangedMpByMentalCondition(BASE_MENTAL_CONDITION keyword, int mpAmount, int correctionValue) { return default; }
public int ChangeMp(int newMp) { return default; }
public void UseMpDefault(int value) { }
public virtual void OnChangeMp(int oldMp, int newMp) { }
public void OnChangeMpOther(BattleUnitModel mpChangeUnit, int oldMp, int newMp) { }
public int GetPrevTurnMpOnCmdPhase() { return default; }
public int GetPrevTurnHpOnCmdPhase() { return default; }
public int GetPrevTurnIntSpeedOnCmdPhase() { return default; }
public void SetChangeStatAndPanicType(bool includeChangeStat = true) { }
#endregion

// Combat, Damage & Break
public virtual void OnResult_OnAction(BattleActionModel action, CoinModel coin) { }
public void OnResult_OnParrying(BattleActionModel action, BattleActionModel oppoAction, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public void OnResult_AfterCheckCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public COIN_RESULT GetForcedCoinResult() { return default; }
public COIN_RESULT GetForcedCoinResultOnAction(BattleActionModel action) { return default; }
public COIN_RESULT GetForcedCoinResultOnParrying(BattleActionModel action, BattleActionModel oppoAction) { return default; }
public COIN_RESULT GetForcedOpponentCoinResultOnParrying(BattleActionModel action, BattleActionModel oppoAction) { return default; }
public virtual bool OverwriteCoinProb(SkillModel skill, float originProb, out float prob) { return default; }
public virtual float GetCoinProbAdderByAbility() { return default; }
public bool OverwriteCriticalResult(BattleActionModel action, CoinModel coin, bool tempCritical, out Il2CppSystem.Nullable<bool> overwriteCriticalResult) { return default; }
public virtual void OnAddCoinByAbility(BattleActionModel action, CoinModel newCoin, BATTLE_EVENT_TIMING timing) { }
public bool CheckReroll(BattleActionModel action, CoinModel coin, bool isCritical) { return default; }
public float GetCoinProbAdder() { return default; }
public void SetDuelRank(int rank) { }
public int GetDuelRank() { return default; }
public virtual void FirstBsGaugeDown(BattleUnitModel giver, int value, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null, bool checkBreak = true) { }
public void AllBsGaugeDown(BattleUnitModel giver, int value, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null, bool checkBreak = true) { }
public void LastBsGaugeDown(BattleUnitModel giver, int value, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null, bool checkBreak = true) { }
public void AllBsGaugeUp(BattleUnitModel giver, int value, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null) { }
public int FirstBsGaugeUp(BattleUnitModel giverOrNull, int value, BATTLE_EVENT_TIMING timing, bool onGiveExplosion, ABILITY_SOURCE_TYPE abilitySrc, BattleActionModel actionOrNull, CoinModel coinOrNull, BUFF_UNIQUE_KEYWORD keyword) { return default; }
public float GetGiveBsGaugeUpMultiplier(bool onGiveExplosion, BattleActionModel actionOrNull, CoinModel coinOrNull, BattleUnitModel target) { return default; }
public int GetGiveBsGaugeUpAdder(bool onGiveExplosion, BattleActionModel actionOrNull, CoinModel coinOrNull) { return default; }
public virtual float GetTakeBsGaugeUpMultiplier(bool onGiveExplosion, BattleActionModel actionOrNull, CoinModel coinOrNull, BattleUnitModel giverOrNull, BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual void OnGiveBsGaugeUp(BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, bool onExplosion, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE abilitySrc) { }
public virtual bool TryChangeTakeBreakSectionDamage(int inputDamage, bool isExplosion, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySource, out int outputDamage, BUFF_UNIQUE_KEYWORD keyword, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, CoinModel coinOrNull) { return default; }
public void VibrationExplosion(BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, AbilityBase ability, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { }
public virtual void OnVibrationExplosion(BattleUnitModel giverOrNull, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE abilitySrc, BATTLE_EVENT_TIMING timing) { }
public virtual void OnVibrationExplosionOtherUnit(BattleUnitModel explodedUnit, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE abilitySrc, BATTLE_EVENT_TIMING timing) { }
public virtual bool CheckSupportiveDefense(BattleUnitModel originTarget, BattleActionModel attackerAction, bool isMainTarget, bool isDuelExpected, DEFENSE_TYPE defenseType, BATTLE_EVENT_TIMING timing) { return default; }
public virtual bool CanTakeSupportiveDefense(BattleUnitModel supportiveDefender, BattleActionModel attackerActionOrNull) { return default; }
public virtual void OnBeforeDefense(BattleActionModel action) { }
public virtual void OnBeforeTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartTurn_BeforeLog(BattleActionModel action, bool isDuelExpected, BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartTurn_AfterLog(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
public void OnBeforeParryingOnce_BeforeLog(BattleActionModel oppoAction) { }
public void OnBeforeParryingOnce_AfterLog(BattleActionModel ownerAction, BattleActionModel oppoAction) { }
public void OnAfterParryingOnce_BeforeLog(PARRYING_RESULT result, BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
public void OnAfterParryingOnce_AfterLog(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing, BattleLog_Parrying lastLogOrNull) { }
public virtual void OnWinParrying(BattleActionModel ownerAction, BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
public virtual void OnLoseParrying(BattleActionModel ownerAction, BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
public virtual void OnWinDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, int parryingCount, int remainedOwenrCoin, int remainedOpponentCoin, BATTLE_EVENT_TIMING timing) { }
public virtual void OnLoseDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, int parryingCount, int remainedOwenrCoin, int remainedOpponentCoin, BATTLE_EVENT_TIMING timing) { }
public virtual void OnLoseDuelOtherUnit(BattleActionModel loserAction, BattleActionModel winneraction, BATTLE_EVENT_TIMING timing) { }
public virtual void OnDuelAfter_BeforeLog(BattleActionModel selfAction, BattleActionModel oppoAction, int parryingCount, int selfRemainedCoin, int oppoRemainedCoin, PARRYING_RESULT result, BATTLE_EVENT_TIMING timing) { }
public void OnDuelAfter_AfterLog(BattleActionModel action, int selfRemainedCoin, int oppoRemainedCoin, PARRYING_RESULT result, BATTLE_EVENT_TIMING timing) { }
public void OnStartBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public void BehaveDetail(BattleActionModel action, BattleRunLog runLog, BattleLog actionLog, BattleActionModel attackerActionOrNull, BattleActionModel loserActionOrNull) { }
public void GiveAttackDamage(BattleActionModel action, BattleRunLog runLog, BattleLog actionLog, BattleActionModel attackerActionOrNull, BattleActionModel loserActionOrNull) { }
public void BeforeAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnBeforeAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public void OnAttackCanceledByAbility(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnBeforeStartCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public void OnCanceledByLackOfBuffsAtStartCoin(BattleActionModel action, CoinModel coin, List<BUFF_UNIQUE_KEYWORD> lackOfBuffs, BATTLE_EVENT_TIMING timing) { }
public virtual void OnCriticalIsActivated(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing, Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { }
public int SetEvadeCondition(BattleActionModel action, BattleRunLog runLog, BattleLog_Evade evadeLog, BattleActionModel attackerAction) { return default; }
public void OnSucceedEvade(BattleActionModel evadeAction, BattleActionModel attackAction, BATTLE_EVENT_TIMING timing) { }
public void OnFailedEvade(BattleActionModel evadeAction, BattleActionModel attackAction, BATTLE_EVENT_TIMING timing) { }
public void OnAttackConfirmed(BattleActionModel action, CoinModel coin, BattleUnitModel target, BATTLE_EVENT_TIMING timing) { }
public void OnTakeAttackConfirmed(BattleActionModel action, CoinModel coin, BattleUnitModel attacker, BATTLE_EVENT_TIMING timing) { }
public void BeforeGiveAttackDamage(BattleActionModel action, CoinModel coin, BattleUnitModel target, Il2CppSystem.Nullable<bool> isWinDuel, bool isCritical, BATTLE_EVENT_TIMING timing) { }
public virtual void BeforeTakeAttackDamage(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual int TakeAttackHpDamage(BattleActionModel attackerAction, CoinModel coin, int value, bool isWinDuel, bool isCritical, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BATTLE_EVENT_TIMING timing, out int hpDamage, out int realHpDmg) { return default; }
public int GiveHpDamage(BattleActionModel attackerAction, CoinModel coin, BattleUnitModel target, int value, out int hpDamage, out int realHpDmg, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, bool isWinDuel, bool isCritical = false, AbilityBase ability = null) { return default; }
public virtual int TakeHpDamage(BattleActionModel attackerAction, CoinModel coin, BattleUnitModel attacker, int value, out int hpDamage, out int realHpDmg, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, bool isWinDuel, bool isCritical = false, AbilityBase ability = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public virtual void OnGiveHpDamage(BattleUnitModel target, int value, int hpDmg, DAMAGE_SOURCE_TYPE source, BATTLE_EVENT_TIMING timing, BattleActionModel attackerAction) { }
public virtual int ChangeAttackDamage(BattleActionModel action, BattleUnitModel target, CoinModel coin, int resultDmg, ref bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
public virtual int ChangeTakeDamage(BattleActionModel attackActionOrNull, CoinModel coinOrNull, int resultDmg, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, int preCalculatedDmg = 0) { return default; }
public void CheckBreak(BattleUnitModel attacker, BATTLE_EVENT_TIMING timing, BattleActionModel attackerActionOrNull, CoinModel attackerCoinOrNull, int hpDmg, DAMAGE_SOURCE_TYPE dmgSrcType) { }
public virtual void OnBreak(BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, bool isBreakForcely) { }
public virtual void OnBreakOtherUnit(BattleUnitModel breakedUnit, BATTLE_EVENT_TIMING timing) { }
public void OnCheckBreak(List<BreakSection> usedSections, BATTLE_EVENT_TIMING timing, BattleUnitModel attacker, BattleActionModel attackerActionOrNull, CoinModel attackerCoinOrNull, int hpDmg, DAMAGE_SOURCE_TYPE dmgSrcType) { }
public void OnZeroHp() { }
public virtual void FakeDie(BattleUnitModel killer, BATTLE_EVENT_TIMING timing) { }
public void OnFakeDie(BATTLE_EVENT_TIMING timing) { }
public virtual void Die(BattleUnitModel killerOrNull, BattleActionModel actionOrNull, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public virtual void OnDie(BattleUnitModel killerOrNull, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
public virtual void OnDieView(BattleUnitView view, bool isRealDie, BattleSkillViewer takeSkill) { }
public void OnDieForOtherUnits(BattleUnitModel killer, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
public virtual void OnDieOtherUnit(BattleUnitModel killer, BattleUnitModel deadUnit, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
public virtual void OnDieOtherUnit_Retreated(BattleUnitModel killer, BattleUnitModel deadUnit, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
public virtual void OnDieOtherUnit_Disappeared(BattleUnitModel killer, BattleUnitModel deadUnit, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
public void OnDieAbility(BattleUnitModel killerOrNull, BattleActionModel actionOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void OnDieSystem() { }
public virtual void OnRetreatOtherUnit(BattleUnitModel retreatUnit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public virtual void OnRetreatOtherUnit_Retreated(BattleUnitModel retreatUnit, BATTLE_EVENT_TIMING timing) { }
public virtual void OnTakeAttackDamage(BattleActionModel action, CoinModel coin, int realDmg, int hpDamage, BATTLE_EVENT_TIMING timing, bool isCritical) { }
public void OnTakeAttackDamageForOtherUnits(BattleActionModel action, int realDmg, int hpDamage, BATTLE_EVENT_TIMING timing) { }
public virtual void OnTakeAttackDamageOtherUnit(BattleActionModel action, int realDmg, int hpDmg, BattleUnitModel attackedUnit, BATTLE_EVENT_TIMING timing) { }
public virtual void OnTakeAttackDamageAbility(BattleActionModel action, CoinModel coin, int totalDmg, int hpDamage, BATTLE_EVENT_TIMING timing, bool isCritical) { }
public virtual void OnSucceedAttack(BattleActionModel action, CoinModel coin, BattleUnitModel target, int finalDmg, int realDmg, int realHpDmg, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
public void OnRollOneCoin_AfterAttack(BattleActionModel action, CoinModel coin, int value, BATTLE_EVENT_TIMING timing) { }
public virtual void OnEndCoin_BeforeLog(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public virtual void OnEndCoin_AfterLog(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
public virtual void OnEndAttack(BattleActionModel action, Il2CppSystem.Nullable<bool> isWinDuel, int accumulatedDmg, int accumulatedHpDmg, BATTLE_EVENT_TIMING timing, BattleLog_Duel duelLog = null) { }
public virtual void OnEndAttackOtherUnit(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnStartEnemyAttack(BattleActionModel opponentAction, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
public virtual void OnEndEnemyAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public int EquipDamageReduction(BattleActionModel action, BattleRunLog runLog, BattleLog_Guard defenseLog, BattleActionModel attackerAction, Il2CppSystem.Nullable<bool> isWinDuel = null) { return default; }
public void EquipShield(BattleActionModel action, BattleRunLog runLog, BattleLog_Guard defenseLog, BattleActionModel attackerAction) { }
public virtual void OnEndBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnEndBehave_Refresh(BattleActionModel action) { }
public virtual void OnEndTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public void OnEndTurn_After() { }
public virtual void DoneWithAction(BattleActionModel action) { }
public bool IsRunUniqueAction(UniqueCutInTiming uniqueTiming, BattleActionModel thisAction, BattleActionModel mainAction, BattleActionModel oppoActionOrNull) { return default; }
public virtual int GetSkillPowerAdder(BattleActionModel action, COIN_ROLL_TYPE rollType, BATTLE_EVENT_TIMING timing) { return default; }
public virtual int GetExpectedSkillPowerAdder(BattleActionModel action, COIN_ROLL_TYPE rollType, SinActionModel expectedTargetSinActionOrNull = null, List<BattleActionModel> prevActions = null) { return default; }
public virtual int GetCoinScaleAdder(BattleActionModel action, BattleActionModel oppoActionOrNull, CoinModel coin) { return default; }
public virtual int GetExpectedCoinScaleAdder(BattleActionModel action, CoinModel coin, COIN_ROLL_TYPE rollType, SinActionModel targetSinActionOrNull) { return default; }
public float GetCoinScaleMultiplier(CoinModel coin) { return default; }
public float GetExpectedCoinScaleMultiplier(CoinModel coin, COIN_ROLL_TYPE rollType) { return default; }
public Il2CppSystem.Nullable<int> OverrideCoinScale(CoinModel coin) { return default; }
public virtual int GetParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult, int parryingCount) { return default; }
public virtual int GetExpectedParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoActionOrNull, int oppoResult) { return default; }
public int GetOpponentParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
public int GetExpectedOpponentParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
public virtual int GetSkillPowerResultAdder(BattleActionModel action, BATTLE_EVENT_TIMING timing) { return default; }
public virtual int GetExpectedSkillPowerResultAdder(BattleActionModel action, List<BattleActionModel> prevActions, SinActionModel expectedTargetSinAction) { return default; }
public virtual int GetAttackDmgAdder(BattleActionModel action, BattleUnitModel target) { return default; }
public virtual int GetExpectedAttackDmgAdder(BattleActionModel action, BattleUnitModel targetOrNull) { return default; }
public virtual float GetAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel target, bool isWinDuel, bool isCritical, bool isOneSideAttack, OneCoinLog_Attack forEditorItCanBeNull = null) { return default; }
public virtual float GetExpectedAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel targetOrNull, SinActionModel targetSinActionOrNull) { return default; }
public int GetTakeAttackDmgAdder(BattleActionModel action, BattleUnitModel attacker) { return default; }
public int GetExpectedTakeAttackDmgAdder(BattleActionModel action, BattleUnitModel attacker) { return default; }
public virtual float GetTakeAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel attacker, bool isCritical) { return default; }
public virtual float GetExpectedTakeAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel attacker) { return default; }
public virtual int GetAttckHpDmgAdder(BattleUnitModel target) { return default; }
public virtual int GetExpectedAttckHpDmgAdder(BattleUnitModel target) { return default; }
public int GetTakeHpDmgAdder() { return default; }
public int GetExpectedTakeHpDmgAdder() { return default; }
public float GetCriticalChance(out Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { return default; }
public Il2CppSystem.Nullable<float> OverwriteCriticalChance() { return default; }
public float GetTakeCriticalChanceAdder() { return default; }
public float GetCriticalDamageRatio(BattleActionModel action, Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { return default; }
public float GetCriticalDamageRatioAdder(BattleActionModel action, out Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { return default; }
public float GetCriticalDamageRatioResultMultiplier(BattleActionModel action) { return default; }
public virtual float GetGiveSwitchVibrationStackMultiplier(BUFF_UNIQUE_KEYWORD keyword, int inputStack, int inputTurn, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { return default; }
public float GetGiveSwitchVibrationTurnMultiplier(BUFF_UNIQUE_KEYWORD keyword, int inputStack, int inputTurn, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { return default; }
public virtual int GetAttackWeightAdder(BattleActionModel action) { return default; }
public virtual float GetTakeAttackHpDamageBonus(BattleUnitModel attacker) { return default; }
public int GiveHpDamageAppliedAttributeResist(BattleUnitModel target, int value, out int hpDamage, ATTRIBUTE_TYPE type, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { return default; }
public void RightBeforeTakeHpDamage(ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BUFF_UNIQUE_KEYWORD keyword, BattleActionModel actionOrNull, BattleUnitModel attackerOrNull, DAMAGE_SOURCE_TYPE dmgSrc, BATTLE_EVENT_TIMING timing) { }
public virtual int TakeHpDamageAppliedAttributeResist(int value, out int hpDamage, ATTRIBUTE_TYPE type, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public void OverwriteAttributeResistDamage(ATTRIBUTE_TYPE type, BUFF_UNIQUE_KEYWORD keyword, out ATTRIBUTE_TYPE output) { }
public void RightAfterTakeHpDamageAppliedAttributeResist(ATTRIBUTE_TYPE type, int damage, int hpDamage, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword) { }
public int GiveHpDamageAppliedAtkResist(BattleUnitModel target, int value, out int hpDamage, ATK_BEHAVIOUR type, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { return default; }
public virtual int TakeHpDamageAppliedAtkResist(int value, out int hpDamage, ATK_BEHAVIOUR type, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public int GiveHpDamageAppliedAttributeAndAtkResist(BattleUnitModel target, int value, out int hpDamage, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { return default; }
public virtual int TakeHpDamageAppliedAttributeAndAtkResist(int value, out int hpDamage, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public virtual int TakeSinBuffHpDamage(int value, out int hpDamage, BATTLE_EVENT_TIMING timing, List<BattleUnitModel> relatedUnitsOrNull, bool isForced, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, ATTRIBUTE_TYPE overwriteAttributeType = (ATTRIBUTE_TYPE)12, int overwriteDmg = 0) { return default; }
public virtual int TakeSinBuffHpDamage(int value, out int hpDamage, BATTLE_EVENT_TIMING timing, List<BattleUnitModel> relatedUnitsOrNull, bool isForced, out bool isImmune, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, ATTRIBUTE_TYPE overwriteAttributeType = (ATTRIBUTE_TYPE)12, int overwriteDmg = 0) { return default; }
public virtual int TakeSinBuffHpDamageAppliedAttributeResist(int value, out int hpDamage, ATTRIBUTE_TYPE type, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public virtual void OnTakeMpDmg_SinBuff(int value, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword) { }
public int GiveAbsHpDamage(BattleUnitModel target, int value, out int hpDamage, out int damageToShield, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { return default; }
public virtual int TakeAbsHpDamage(BattleUnitModel attackerOrNull, int value, out int hpDamage, out int damageToShield, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null, List<BattleUnitModel> relatedUnitsOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, bool deactivePassedBreakSection = false) { return default; }
public void OnTryTakeHpDamage(int finalDamage, int hpDamage, BattleActionModel actionOrNull, BattleUnitModel attackerOrNull, BATTLE_EVENT_TIMING timing) { }
public virtual void OnTakeHpDamage(int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, List<BattleUnitModel> relatedUnitsOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, ATTRIBUTE_TYPE attributeOrNone = (ATTRIBUTE_TYPE)12) { }
public virtual void OnTakeHpDamageOtherUnit(BattleUnitModel damaged, int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, List<BattleUnitModel> relatedUnitsOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
public virtual int ChangeMpDamage(int resultDmg, BattleActionModel actionOrNull, BASE_MENTAL_CONDITION mentalConditionOrNone, BUFF_UNIQUE_KEYWORD keywordOrNone, AbilityBase abilityOrNull, BATTLE_EVENT_TIMING timing) { return default; }
public int GiveMpDamage(BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, out int loseAmount, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, AbilityBase abilityOrNull = null) { return default; }
public virtual int TakeMpDamage(BattleUnitModel attackerOrNull, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, out int loseAmount, BattleActionModel attackerActionOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, AbilityBase abilityOrNull = null) { return default; }
public float GetTakeMpDmgMultiplier(BattleUnitModel attackerOrNull, DAMAGE_SOURCE_TYPE srcType, BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetTakeMpDmgAdder(BattleUnitModel attackerOrNull, DAMAGE_SOURCE_TYPE sourceType, BattleActionModel attackerActionOrNull) { return default; }
public void OnGiveMpDamage(BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing) { }
public virtual void OnTakeMpDamage(BattleUnitModel attacker, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BASE_MENTAL_CONDITION mentalConditionOrNone, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD buffKeyword = BUFF_UNIQUE_KEYWORD.None) { }
public void OnTakeMpDamageAbnormality(BattleUnitModel attacker, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BASE_MENTAL_CONDITION mentalConditionOrNone, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD buffKeyword = BUFF_UNIQUE_KEYWORD.None) { }
public int GiveMpDamageAppliedAttributeResist(BattleUnitModel target, int value, ATTRIBUTE_TYPE type, BATTLE_EVENT_TIMING timing, AbilityBase abilityOrNull = null) { return default; }
public virtual int TakeMpDamageAppliedAttributeResist(int value, ATTRIBUTE_TYPE type, BATTLE_EVENT_TIMING timing, AbilityBase abilityOrNull = null) { return default; }
public int GiveAbsMpDamage(BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, AbilityBase abilityOrNull = null) { return default; }
public virtual int TakeAbsMpDamage(BattleUnitModel attackerOrNull, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BUFF_UNIQUE_KEYWORD buffKeyword = BUFF_UNIQUE_KEYWORD.None, BASE_MENTAL_CONDITION mentalConditionOrNone = BASE_MENTAL_CONDITION.None, AbilityBase abilityOrNull = null) { return default; }
public virtual void OnTakeMpDamageOther(BattleUnitModel mpDmgUnit, BattleUnitModel attackerOrNull, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BUFF_UNIQUE_KEYWORD buffKeyword, BattleActionModel actionOrNull) { }
public int TakeSinBuffMpDamage(int value, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None, AbilityBase abilityOrNull = null) { return default; }
public virtual void OnKillTarget(BattleActionModel actionOrNull, CoinModel coinOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel killer = null) { }
public void OnKillTargetByOtherAlly(BattleActionModel actionOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
public bool CheckAffectOtherUnitMpOnDie(bool isAlly, bool isRecover) { return default; }
public virtual void OnFakeKillTarget(BattleActionModel actionOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel killer = null) { }
public void ReanimateFakeDead() { }
public void InstantDeath(DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel killerOrNull = null, BattleActionModel actionOrNull = null) { }
public virtual void OnGiveImmortalState(BattleUnitModel immortalTaker, BATTLE_EVENT_TIMING timing) { }
public void InstantDeathIgnoreImmortal(DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel killerOrNull = null, BattleActionModel actionOrNull = null) { }
public virtual void OnActivateImmortality(BattleUnitModel attackerOrNull, BattleUnitModel immortalActivator, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null) { }
public void AddShield(int value, bool isVolatile, ABILITY_SOURCE_TYPE source, BATTLE_EVENT_TIMING timing, SHIELD_MANAGABLE_TYPE managableType = SHIELD_MANAGABLE_TYPE.DEFAULT, AbilityBase connectionOrNull = null) { }
public virtual void ReduceShield(BATTLE_EVENT_TIMING timing, int value, BattleUnitModel attackerOrNull) { }
public virtual void ReduceManagableLimitTypeShield(BATTLE_EVENT_TIMING timing, int value) { }
public virtual void ReduceShieldByConnectedAbility(BATTLE_EVENT_TIMING timing, int value, BattleUnitModel attackerOrNull, AbilityBase connectedAbility) { }
public virtual void OnAddShield(BATTLE_EVENT_TIMING timing, int value) { }
public virtual void OnReduceShield(BATTLE_EVENT_TIMING timing, int old, int value, BattleUnitModel attackerOrNull) { }
public virtual void OnDestroyShield(BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull) { }
public virtual void OnResetShield(BATTLE_EVENT_TIMING timing) { }
public bool CanResetShield() { return default; }
public void ResetShield(BATTLE_EVENT_TIMING timing, bool force = false) { }
public int GetManagableLimitTypeShield() { return default; }
public List<CharacterState.Shield> GetShieldByConnectedAbility(AbilityBase ability) { return default; }
public int GetShieldValueByConnectedAbility(AbilityBase ability) { return default; }
public void Break(BattleUnitModel attackerOrNull, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrnull = null, CoinModel coinOrNull = null, bool isPureBreak = true, int hpDmg = 0, DAMAGE_SOURCE_TYPE dmgSrcType = DAMAGE_SOURCE_TYPE.NONE, bool isBreakForcely = false) { }
public void OnEnemyBrokenByAttacker(BattleUnitModel breaked, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, int hpDmg) { }
public void OnEnemyPartDestroyedByAttacker(BattleUnitModel_Abnormality_Part breaked, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType) { }
public void BreakForcely(BattleUnitModel attackerOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, bool thisTurnOnly, BattleActionModel actionOrNull = null, bool isPureBreak = true) { }
public void OnBreakForcely(BattleUnitModel attackerOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
public void DeactiveBreakIfLessThan(int value) { }
public void RecoverBreak(BATTLE_EVENT_TIMING timing) { }
public bool ForceToDeactiveBreakSections(int index) { return default; }
public bool ForceToDeactiveFistBreakSection() { return default; }
public virtual void OnRecoverBreak(BATTLE_EVENT_TIMING timing) { }
public virtual void RecoverBreakExceptForcedIncludeNextTurn() { }
public virtual void RecoverBreakExceptForced() { }
public virtual void RecoverBreakOnRoundStartExceptForced() { }
public int GetBrokenSectionCountThisRound() { return default; }
public int GetBrokenSectionCountPrevRound() { return default; }
public void SetBreakSection() { }
public List<BreakSection> GetBreakSections() { return default; }
public List<BreakSection> GetOriginBreakSections() { return default; }
public void RecoverAllBreakActive() { }
public void RecoverAllBreakSections() { }
public void ForceToAddBreakAdder(int v) { }
public void RecoverBreakStateOnly(BATTLE_EVENT_TIMING timing) { }
public virtual void RecoverAllBreak(BATTLE_EVENT_TIMING timing) { }
public void ContinueBreak() { }
public int GetHitCoinCountPrevRound() { return default; }
public void AddBreakSectionForcely(int value) { }
public List<int> GetBreakSectionValueList(bool isActiveOnly) { return default; }
public virtual bool IgnoreCheckBreak(DAMAGE_SOURCE_TYPE dmgSrcType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { return default; }
public virtual bool IgnoreBreakExceptForcedCase() { return default; }
public virtual bool IgnoreBreak() { return default; }
public virtual void AddHitThisRound_Old(int dmg, DAMAGE_SOURCE_TYPE dmgSrcType, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BUFF_UNIQUE_KEYWORD buffKeyword, int attackerInstanceID) { }
public virtual void AddHitThisRound(int dmg, DAMAGE_SOURCE_TYPE dmgSrcType, ATTRIBUTE_TYPE attributeType, ATK_BEHAVIOUR atkType, BUFF_UNIQUE_KEYWORD buffKeyword, int attackerInstanceID) { }
public virtual void AddHitRealHpThisRound(int dmg) { }
public virtual void AddHitCoinThisRound(BattleActionModel attackerAction, CoinModel coin, int damage) { }
public int GetHitDamagePrevRound_Old() { return default; }
public int GetHitDamagePrevRound_Old(DAMAGE_SOURCE_TYPE dmgSrcType) { return default; }
public int GetHitDamagePrevRound_Old(ATTRIBUTE_TYPE attributeType) { return default; }
public int GetHitDamagePrevRound_Old(ATK_BEHAVIOUR atkType) { return default; }
public int GetHitDamagePrevRound_Old(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetHitDamagePrevRound_Old(BattleUnitModel attacker) { return default; }
public int GetHitDamagePrevRound() { return default; }
public int GetHitDamagePrevRound(DAMAGE_SOURCE_TYPE dmgSrcType) { return default; }
public int GetHitDamagePrevRound(ATTRIBUTE_TYPE attributeType) { return default; }
public int GetHitDamagePrevRound(ATK_BEHAVIOUR atkType) { return default; }
public int GetHitDamagePrevRound(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetHitDamagePrevRound(BattleUnitModel attacker) { return default; }
public int GetHitAttackDamagePrevRound() { return default; }
public int GetHitAttackDamagePrevRound(BattleUnitModel attacker) { return default; }
public int GetHitDamageThisRound_Old() { return default; }
public int GetHitDamageThisRound_Old(DAMAGE_SOURCE_TYPE dmgSrcType) { return default; }
public int GetHitDamageThisRound_Old(ATTRIBUTE_TYPE attributeType) { return default; }
public int GetHitDamageThisRound_Old(ATK_BEHAVIOUR atkType) { return default; }
public int GetHitDamageThisRound_Old(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetHitDamageThisRound_Old(BattleUnitModel attacker) { return default; }
public int GetHitDamageThisRound() { return default; }
public int GetHitDamageThisRound(DAMAGE_SOURCE_TYPE dmgSrcType) { return default; }
public int GetHitDamageThisRound(ATTRIBUTE_TYPE attributeType) { return default; }
public int GetHitDamageThisRound(ATK_BEHAVIOUR atkType) { return default; }
public int GetHitDamageThisRound(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetHitDamageThisRound(BattleUnitModel attacker) { return default; }
public int GetHitRealHpDamageThisRound() { return default; }
public int GetHitAttackDamageThisRound() { return default; }
public int GetHitAttackDamageThisRound(BattleUnitModel attacker) { return default; }
public int GetTotalTakeDamageInThisBattle_Old() { return default; }
public int GetTotalTakeDamageInThisBattle() { return default; }
public bool TryOverwriteHpDamageTriggerValue(AbilityBase targetAbility, int value, int hpDamage, out int result) { return default; }
public void RecalculateBreakSection(int newMaxHp) { }
public bool CanSupportiveAttack() { return default; }
#endregion

// Skills, Actions & Targeting
public virtual bool IsUsingCustomizedSkillTargeting() { return default; }
public virtual void ForceToCustomizeSkillTargeting() { }
public Il2CppSystem.Nullable<int> OverwriteSkillID(int originID) { return default; }
public virtual int GetSkillNum(UnitAttribute attribute, int index) { return default; }
public virtual List<SkillModel> GetSkillList() { return default; }
public int GetDefaultDefenseSkillID(int slotIndex) { return default; }
public List<int> GetDefenseSkillIDList() { return default; }
public void AddDefenseSkillByID(int defenseSkillId) { }
public void AddDefaultSkillById(int defaultSkillId) { }
public int GetSupportiveDefenseSkillID(BattleUnitModel originTarget, BattleActionModel attackerAction, DEFENSE_TYPE defenseType, BATTLE_EVENT_TIMING timing) { return default; }
public bool ReplaceSkillAtoB(int a, int b, int slotIndex = -1) { return default; }
public void ReplaceReadySkillAtoB(int b, int a = -1, int slotIndex = -1) { }
public void AddSkillToSkillPool(int skillID, int num = 1) { }
public bool HasSkillAsDefaultSkill(SkillModel skill) { return default; }
public bool HasSkillAsDefaultSkillIncludeDefenseSkill(SkillModel skill) { return default; }
public bool HasSkillWithOperator(OPERATOR_TYPE type) { return default; }
public Dictionary<int, int> GetOriginalSkillPool() { return default; }
public int GetOriginalSkillByTier(int targetTier) { return default; }
public void SetOverrideDefense(int defense) { }
public List<BattleActionModel> GetDoneActionsThisTurn() { return default; }
public List<BattleActionModel> GetDoneActionsPrevTurn() { return default; }
public List<int> GetRemainedSkillsInSinPocket() { return default; }
public void ReservateToCutInAction(BattleActionModel action, BattleActionModelManager.RESERVE_CUT_IN_ACTION_TYPE reserveType, bool removeDuel) { }
public void CutInDefenseActionForcely(BattleActionModel action, bool first = false) { }
public void CutInActionPrevOtherAction(BattleActionModel action, BattleActionModel otherAction, SKILL_TARGET_TYPE overwritedTargetType = SKILL_TARGET_TYPE.NONE) { }
public void CutInAction(BattleActionModel action, SKILL_TARGET_TYPE overwritedTargetType = SKILL_TARGET_TYPE.NONE, BattleActionModelManager.CUT_IN_ACTION_TYPE insertType = BattleActionModelManager.CUT_IN_ACTION_TYPE.ZERO_INDEX) { }
public void AddAction(BattleActionModel action) { }
public void RemoveDefenseActionForcely(BattleActionModel action) { }
public void RemoveAction(BattleActionModel action) { }
public void CheckReuseAction(BattleActionModel action, SKILL_TARGET_TYPE overwritedTargetType = SKILL_TARGET_TYPE.NONE) { }
public bool ReuseAction(BattleActionModel action, out BattleActionModel genAction, bool canDuel = false) { return default; }
public bool ReuseAction(BattleActionModel action, SKILL_TARGET_TYPE targetType, bool canDuel = false) { return default; }
public void SetSinPocket(List<int> serverData) { }
public UnitSinModel GetNotSelectedUnitSin(SORT_SKILL_BY_INDEX sortType, List<UnitSinModel> exceptList = null) { return default; }
public List<UnitSinModel> GetNotSelectedSinList(List<UnitSinModel> exceptList = null) { return default; }
public void OnUseSin(UnitSinModel sin) { }
public ATTRIBUTE_TYPE GetPrimeAttribute(SinActionModel sinaction) { return default; }
public virtual void AddBattleAction(BattleActionModel action) { }
public bool RemoveBattleAction(BattleActionModel action) { return default; }
public void SortActionList() { }
public List<BattleActionModel> GetSortedActionList() { return default; }
public List<BattleActionModel> GetPrevActionList(BattleActionModel action) { return default; }
public void SetDoneDefenseAction() { }
public void ResetDoneDefenseActionDuringBattle() { }
public bool UsedDefenseAction() { return default; }
public BattleActionModel GetFirstAction() { return default; }
public BattleActionModel GetLastAction() { return default; }
public BattleActionModel GetFirstAttackAction() { return default; }
public BattleActionModel GetFirstDefenseAction() { return default; }
public BattleActionModel GetLastAttackAction() { return default; }
public BattleActionModel GetLastDefaultAttackAction() { return default; }
public bool IsFirstAction(BattleActionModel action) { return default; }
public bool IsLastAction(BattleActionModel action) { return default; }
public bool IsFirstAttackAction(BattleActionModel action) { return default; }
public bool IsFirstDefenseAction(BattleActionModel action) { return default; }
public bool IsLastAttackAction(BattleActionModel action) { return default; }
public bool IsLastDefaultAttackAction(BattleActionModel action) { return default; }
public bool DidActionPrevTurn(int skillID) { return default; }
public virtual int GetActionSlotAdder() { return default; }
public int GetOneSkillID(SinActionModel sinAction) { return default; }
public int GetSinActionListCount() { return default; }
public int GetPermanentSinActionListCount() { return default; }
public List<SinActionModel> GetSinActionList() { return default; }
public SinActionModel GetEmptySinAction() { return default; }
public SinActionModel GetSinAction(int index) { return default; }
public List<SinActionModel> GetSortedSinActionList() { return default; }
public virtual SinActionModel GetFirstTargetSinAction() { return default; }
public SinActionModel GetFirstSinAction() { return default; }
public void AddSinAction(SinActionModel sinaction) { }
public BattleActionModel AddNewSinActionModelWithSkill(int skillID) { return default; }
public SinActionModel AddNewSinActionModel() { return default; }
public void InitSinActionList(List<SinActionModel> list) { }
public void DestroyAllSinActionModels() { }
public virtual List<PrimeTargetData> GetPrimeTargets(BattleActionModel action) { return default; }
public virtual void OverwriteTargetableList(BattleActionModel action, List<SinActionModel> targetableSlotListOrNull, List<BattleUnitModel> origianlTargetListOrNull) { }
public virtual void OnSettingIncontrollableUnitTargets() { }
public bool CanChangeMainTargetRegardlessSpeed(BattleActionModel selfAction, BattleActionModel oppoAction) { return default; }
public virtual void CreateSlotWeightConditions() { }
public List<Il2CppSystem.Type> FindSlotWeightType(string fullString) { return default; }
public int GetSlotWeight(SinActionModel sinAction) { return default; }
public virtual int GetSlotWeightAdder() { return default; }
public void OnAttributeResonance(ATTRIBUTE_TYPE attribute) { }
public void OnDequeueSin(UnitSinModel sin) { }
public int SinStockAdderWhenUseSkill(ATTRIBUTE_TYPE type) { return default; }
public virtual void OnAddBattleAction(SinActionModel actorAction, SinActionModel targetAction) { }
public virtual void OnRemoveBattleAction(SinActionModel actorAction) { }
public bool DiscardSkill(BATTLE_EVENT_TIMING timing, SORT_SKILL_BY_INDEX sortType, BattleActionModel actionOrNull, List<UnitSinModel> exceptList = null) { return default; }
public bool DiscardThisSlotOtherSkill(BATTLE_EVENT_TIMING timing, BattleActionModel action) { return default; }
public bool ForceToDiscardSin(UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { return default; }
public void DiscardSin(UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
public void BeforeDiscardSin(UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
public void OnDiscardSin(UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
public bool DiscardMultipleSkillsWithAscending(BATTLE_EVENT_TIMING timing, SORT_SKILL_BY_INDEX sortType, int num, BattleActionModel actionOrNull) { return default; }
public void DiscardAllNotSelectedSkill(BATTLE_EVENT_TIMING timing, SORT_SKILL_BY_INDEX sortType, BattleActionModel actionOrNull) { }
public virtual void OnDiscardSinOtherUnit(BattleUnitModel discardUnit, UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
public List<UnitSinModel> GetDiscardedSinThisTurnList() { return default; }
public bool IsDiscardedSinThisTurn() { return default; }
public List<UnitSinModel> GetDiscardedSinPrevTurnList() { return default; }
public bool IsDiscardedSinPrevTurn() { return default; }
public int GetDiscardedSinNumPrevTurn() { return default; }
public void CheckConcentratedAttackSlotState(BATTLE_EVENT_TIMING timing) { }
public void OnCheckConcentratedAttackSlotState(BATTLE_EVENT_TIMING timing) { }
public bool CanGiveConcentratedAttack(BattleActionModel action) { return default; }
public bool HasConcentratedData(int slotIndex) { return default; }
public int GetContinuedConcentratedAttackTurn(BattleActionModel atttackerAction, SinActionModel targetSinActionOrNull) { return default; }
public int GetContinuedConcentratedAttackTurn(BattleActionModel atttackerAction) { return default; }
public int GetContinuedConcentratedAttackTurn(int slotIndex, int attackerInstanceID) { return default; }
public int GetMaxContinuedConcentratedAttackTurn(int attackerInstanceID) { return default; }
public void CheckConcentratedAttackData(BattleActionModel attackerAction, SinActionModel hitSinAction) { }
public void ResetConcentratedAttackData(int attackerInstanceID) { }
public void ResetConcentratedAttackData(int exceptionSlotIndex, int attackerInstanceID, bool removeOtherSlot) { }
public void SinkingSurge(int value, BATTLE_EVENT_TIMING timing, BattleUnitModel giver, AbilityBase ability, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { }
public void OnSinkingSurge(BattleUnitModel giver, int sinkingSurgeDmg) { }
public void LacerationSurge(int value, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, AbilityBase ability, BattleActionModel actionOrNull = null, CoinModel coinOrNull = null) { }
public void OnUseBloodDinnerUnit(BattleUnitModel usedUnit, int stack, BATTLE_EVENT_TIMING timing) { }
public virtual bool BeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing, out int newSkillID) { return default; }
public void OnChangeSkillBeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
public virtual void OnPickSkills() { }
public void SaveThisTurnState(BATTLE_EVENT_TIMING timing) { }
#endregion

// Buffs & Debuffs
public void RightBeforeGiveBuffBySkill(SkillModel skill, CoinModel coinOrNull, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
public virtual void RightBeforeGiveBuffBySkillAbility(SkillModel skill, CoinModel coinOrNull, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
public void RightBeforeOtherUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
public bool AddBuff_Variable(MediatedBuffData buff, int stack) { return default; }
public bool AddBuff_NonGiver(BUFF_UNIQUE_KEYWORD newKeyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, out int addedStack, out int addedTurn, out int overStack, out int overTurn) { return default; }
public bool AddMentalBuff(PANIC_LEVEL panicLevel, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, out int addedStack, out int addedTurn) { return default; }
public bool AddChangePanicTypeBuff(BUFF_UNIQUE_KEYWORD newKeyword, BattleUnitModel giver, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, out int addedStack, out int addedTurn) { return default; }
public bool AddBuff_Giver(BUFF_UNIQUE_KEYWORD newKeyword, int stack, BattleUnitModel giver, BATTLE_EVENT_TIMING timing, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BattleActionModel actionOrNull, out int addedStack, out int addedTurn, out int overStack, out int overTurn, bool mainKeywordOnly = false) { return default; }
public bool TryAddBuff_NonGiver(BUFF_UNIQUE_KEYWORD newKeyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, out BUFF_UNIQUE_KEYWORD addedKeyword, out int addedStack, out int addedTurn) { return default; }
public bool TryAddBuff_Giver(BUFF_UNIQUE_KEYWORD newKeyword, int stack, BattleUnitModel giver, BATTLE_EVENT_TIMING timing, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BattleActionModel actionOrNull, out BUFF_UNIQUE_KEYWORD addedKeyword, out int addedStack, out int addedTurn, bool mainKeywordOnly = false) { return default; }
public void CheckOverwriteGivingBuff(ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel target, ref BUFF_UNIQUE_KEYWORD keyword, ref int stack, ref int turn, ref int activeRound) { }
public void CheckOverwriteGettingBuff(ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, ref BUFF_UNIQUE_KEYWORD keyword, ref int stack, ref int turn, ref int activeRound) { }
public void RightAfterGetAnyBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, int overStack, int overTurn) { }
public void RightAfterFailingGetAnyBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, int overStack, int overTurn) { }
public void OnCreateResourceBuff(BuffInfo info, BATTLE_EVENT_TIMING timing) { }
public void RightAfterTakeBuffBySkill(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, BattleUnitModel giver, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical, int afterAdderStack, int afterAdderTurn) { }
public void RightAfterGiveBuffBySkill(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int resultStack, int resultTurn, int activeRound, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
public virtual void RightAfterGiveBuffBySkillAbility(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int resultStack, int resultTurn, int activeRound, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
public void RightAfterOtherUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
public void RightAfterAnyUnitGetAnyBuff(BattleUnitModel receiver, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, int activeRound, BattleUnitModel giverOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, int overStack, int overTurn) { }
public void RightAfterAnyUnitFailingGetAnyBuff(BattleUnitModel receiver, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, int activeRound, BattleUnitModel giverOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, int overStack, int overTurn) { }
public void LoseBuffStack(BUFF_CATEGORY_KEYWORD category, int stack, BATTLE_EVENT_TIMING timing) { }
public void LoseBuffStack(BUFF_UNIQUE_KEYWORD keyword, int stack, BATTLE_EVENT_TIMING timing, int activeRound = 0) { }
public void LoseBuffAllStack(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void LoseBuffTurn(BUFF_UNIQUE_KEYWORD keyword, int turn, BATTLE_EVENT_TIMING timing) { }
public void LoseBuffAllTurn(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void UseBuffStack(BUFF_UNIQUE_KEYWORD keyword, int stack, BATTLE_EVENT_TIMING timing) { }
public void UseBuffAllStack(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, out int usedStack) { }
public void UseBuffTurn(BUFF_UNIQUE_KEYWORD keyword, int turn, BATTLE_EVENT_TIMING timing) { }
public void UseBuffAllTurn(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, out int usedTurn) { }
public int LoseBuffTurnBySkill(BUFF_UNIQUE_KEYWORD keyword, int turn, BATTLE_EVENT_TIMING timing) { return default; }
public void RightAfterLosingBuff(int loseStack, int loseTurn, BuffInfo loseBuffInfo, BATTLE_EVENT_TIMING timing) { }
public int ForceToActivateSinBuffEffect(BattleUnitModel giverOrNull, int loseStack, int loseTurn, Il2CppSystem.Nullable<int> limitOrNull, BATTLE_EVENT_TIMING timing, ATTRIBUTE_TYPE overwriteAttributeType = (ATTRIBUTE_TYPE)12, int overwriteDmg = 0, [Optional] Il2CppStructArray<BUFF_UNIQUE_KEYWORD> targets) { return default; }
public void ForceToActivateBuffEffect(BUFF_UNIQUE_KEYWORD buff, BattleUnitModel giverOrNull, int loseStack, int loseTurn, Il2CppSystem.Nullable<int> limitOrNull, BATTLE_EVENT_TIMING timing) { }
public void BeforeActivateSinBuffEffect(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isForced, Il2CppSystem.Nullable<bool> isCritical) { }
public void OnActivateSinBuffEffect(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int takeDmg, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isForced, Il2CppSystem.Nullable<bool> isCritical) { }
public void OnActivateOtherUnitSinBuffEffect(BUFF_UNIQUE_KEYWORD keyword, BattleUnitModel buffOwner, int takeDmg, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isForced) { }
public virtual void OnActivateOtherUnitBurstReactive(BUFF_UNIQUE_KEYWORD keyword, BattleUnitModel buffOwner, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing) { }
public virtual void OnBurstReactiveActivatedAnyUnit(BattleUnitModel buffOwner, BUFF_UNIQUE_KEYWORD keyword, int loseStack, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, BattleUnitModel giverOrNull) { }
public bool HasSinBuff(BUF_TYPE type) { return default; }
public bool HasBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public bool HasActivatedBuff(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public bool HasChangePanicTypeBuff() { return default; }
public List<BuffModel> GetChangePanicTypeBuff() { return default; }
public bool HasReadyBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public bool HasActivatedBuffWithCategory(BUFF_CATEGORY_KEYWORD category) { return default; }
public void AddBuffToCreatedListLog(BuffInfo buff, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public void ClearBuffsTriggeredData(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public Dictionary<BATTLE_EVENT_TIMING, List<SubBattleLog_BuffInfo>> GetCreatedBuffsInOneTurn() { return default; }
public List<SubBattleLog_BuffInfo> GetCreatedBuffsInOneTurn(BATTLE_EVENT_TIMING timing) { return default; }
public BuffInfo GetBuffInfo(BUFF_UNIQUE_KEYWORD keyword, int activeRound) { return default; }
public List<BuffInfo> GetReadyBuffInfos(BATTLE_EVENT_TIMING timing, bool usingForUI = false) { return default; }
public List<BuffInfo> GetActivatedBuffInfos(BATTLE_EVENT_TIMING timing) { return default; }
public List<BuffInfo> GetActivatedBuffAll_ForUI(BATTLE_EVENT_TIMING timing) { return default; }
public virtual List<BuffInfo> GetBuffInfos(int activeRound) { return default; }
public List<BuffInfo> GetBuffAll(BATTLE_EVENT_TIMING timing = BATTLE_EVENT_TIMING.ALL_TIMING) { return default; }
public List<BuffInfo> GetBuffAllThisRoundOnly(BATTLE_EVENT_TIMING timing = BATTLE_EVENT_TIMING.ALL_TIMING) { return default; }
public void RecordAttackDamamgeByBuff(int realDmg, BUFF_UNIQUE_KEYWORD keyword, bool isByStack) { }
public List<BuffModel> GetActivatedBuffModels() { return default; }
public List<BUFF_UNIQUE_KEYWORD> GetActivatedBuffKeywordWithCategory(BUFF_CATEGORY_KEYWORD category) { return default; }
public List<BuffInfo> GetResourceBuffInfos() { return default; }
public List<BuffInfo> GetBulletBuffInfos() { return default; }
public int GetResourceCountSum() { return default; }
public int GetBulletCountSum() { return default; }
public virtual void RightAfterDestroyAnyBuff(BuffInfo destroyedBuffInfo, BATTLE_EVENT_TIMING timing) { }
public void AddDestroyedBuff(BuffInfo destroyedBuffInfo) { }
public void AddActiveRound1ExceptedBuff(BuffInfo buffInfo) { }
public int GetActivatedBuffStack(BUFF_CATEGORY_KEYWORD category, [Optional] Il2CppStructArray<BUFF_UNIQUE_KEYWORD> exceptions) { return default; }
public int GetActivatedBuffStackNotHasKeyword(BUFF_CATEGORY_KEYWORD category, BUFF_UNIQUE_KEYWORD exception) { return default; }
public int GetActivatedBuffTurn(BUFF_CATEGORY_KEYWORD category, [Optional] Il2CppStructArray<BUFF_UNIQUE_KEYWORD> exceptions) { return default; }
public int GetActivatedBuffStack(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public int GetReadyBuffStack(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public int GetActivatedBuffTurn(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public int GetActivatedBuffSecondaryStack(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public void SetActivatedBuffSecondaryStack(BUFF_UNIQUE_KEYWORD keyword, int stack, bool isMainKeywordOnly = false) { }
public bool IsSwitchableBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public bool IsCollapsableBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetReadyBuffTurn(BUFF_UNIQUE_KEYWORD keyword, bool isMainKeywordOnly = false) { return default; }
public BuffInfo GetActivatedBuf(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public List<BuffInfo> GetActivatedBufs(BUFF_CATEGORY_KEYWORD category) { return default; }
public BuffInfo GetFirstActivatedBuf(BUFF_CATEGORY_KEYWORD category) { return default; }
public BuffInfo GetReadyBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public List<BuffInfo> GetReadyBuffs(BUFF_CATEGORY_KEYWORD category) { return default; }
public BuffInfo GetFirstReadyBuff(BUFF_CATEGORY_KEYWORD category) { return default; }
public BuffInfo GetActivatedBufInfoForParts(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public void LoseBuffStackBySkillOrEgoGift(BUFF_UNIQUE_KEYWORD keyword, int stack, BATTLE_EVENT_TIMING timing) { }
public void OnUseCoinConsume(BattleActionModel action, CoinModel coin, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public bool BlockGivingBuff(BattleActionModel action, BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<int> activeRound, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
public virtual bool CanGetBuffOnFakeDead(BUFF_UNIQUE_KEYWORD keyword, ABILITY_SOURCE_TYPE srcType) { return default; }
public List<SubBattleLog_BuffInfo> GetCreatedBuffsInOneTiming(BATTLE_EVENT_TIMING timing) { return default; }
public void CheckDestroyedBuffs(BATTLE_EVENT_TIMING timing) { }
public void RightAfterGetAnyBuffAtPart(BattleUnitModel_Abnormality_Part part, BUFF_UNIQUE_KEYWORD keyword, int stack, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull) { }
public bool GivePileUpVibrationToSpecial(BattleUnitModel target, BUFF_UNIQUE_KEYWORD switchKeyword, BUFF_UNIQUE_KEYWORD copyKeyword, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionorNull) { return default; }
public bool PileUpVibrationToSpecial(BattleUnitModel giverOrNull, BUFF_UNIQUE_KEYWORD switchKeyword, BUFF_UNIQUE_KEYWORD copyKeyword, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionOrNull) { return default; }
public bool GiveSwitchTargetVibrationToSpecial(BattleUnitModel target, BUFF_UNIQUE_KEYWORD newKeyword, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionOrNull, out int afterStack, out int afterTurn) { return default; }
public bool TakeSwitchVibrationToSpecial(BattleUnitModel giverOrNull, BUFF_UNIQUE_KEYWORD newKeyword, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionOrNull, out int prevStack, out int prevTurn, out int afterStack, out int afterTurn, bool isPileUp = false) { return default; }
public void OnTakePiledUpVibrationToSpecial_Try(BattleUnitModel giverOrNull, BUFF_UNIQUE_KEYWORD originalKeyword, BUFF_UNIQUE_KEYWORD newKeyword, bool isSucceed, bool isTryToPileUp, BATTLE_EVENT_TIMING timing) { }
public void OnTakeSwitchingVibrationToSpecial_Try(BattleUnitModel giverOrNull, BUFF_UNIQUE_KEYWORD originalKeyword, BUFF_UNIQUE_KEYWORD newKeyword, bool isSucceed, BATTLE_EVENT_TIMING timing) { }
public void OnSucceedToGiveSwitchToSpecialVibration(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int prevStack, int prevTurn, int afterStack, int afterTurn, bool isPileUp, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionOrNull) { }
public void OnSucceedToGivePiledUpToSpecialVibration(BattleUnitModel target, BUFF_UNIQUE_KEYWORD originalKeyword, BUFF_UNIQUE_KEYWORD newKeyword, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType, BattleActionModel actionOrNull) { }
public bool IsPossibleToReturnToVibration() { return default; }
public void ReturnBuffAtoB(BUFF_UNIQUE_KEYWORD a, BUFF_UNIQUE_KEYWORD b, BATTLE_EVENT_TIMING timing) { }
public void ForceToDestroyBuff(BUFF_CATEGORY_KEYWORD category, int destroyRound, BATTLE_EVENT_TIMING timing) { }
public void ForceToDestroyBuff(BUFF_UNIQUE_KEYWORD keyword, int destroyRound, BATTLE_EVENT_TIMING timing, bool isMainKeywordOnly = false) { }
public void ForceToDestroyBuffOnRetreat(BATTLE_EVENT_TIMING timing) { }
public void ClearBuff(BATTLE_EVENT_TIMING timing) { }
public void DestroyBuff(BUF_TYPE type, BATTLE_EVENT_TIMING timing) { }
public void DestroyBuff(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void DestroyBuff(BUFF_CATEGORY_KEYWORD category, BATTLE_EVENT_TIMING timing) { }
public void DestroyOnlyOneBuff(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void DestroyBuff(PANIC_LEVEL level, BATTLE_EVENT_TIMING timing) { }
public bool CreatedBuffInOneTurn(BATTLE_EVENT_TIMING timing) { return default; }
public bool CreatedBuffInOneTiming(BATTLE_EVENT_TIMING timing) { return default; }
public int GetPositiveBuffCount() { return default; }
public int GetNegativeBuffCount() { return default; }
public int GetNegativeBuffTotalStack() { return default; }
public void DestroyAllBuffs(BATTLE_EVENT_TIMING timing) { }
public void DestroyAllPositiveBuffs(BATTLE_EVENT_TIMING timing) { }
public void DestroyAllNeutralBuffs(BATTLE_EVENT_TIMING timing) { }
public void DestroyAllNegativeBuffs(BATTLE_EVENT_TIMING timing) { }
public void DestroyAllReadyBuffs(BATTLE_EVENT_TIMING timing) { }
public void DestroyReadyBuffOnly(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void DestroyAllNegativeReadyBuffs(BATTLE_EVENT_TIMING timing) { }
public void HalfAllNegativeBuffs(BATTLE_EVENT_TIMING timing) { }
public void HalfAllNegativeBuffsStackAndTurn(BATTLE_EVENT_TIMING timing) { }
public bool IsMaxStack(BUFF_UNIQUE_KEYWORD keyword, int activeRound, bool onlyMainKeyword) { return default; }
public bool IsMaxTurn(BUFF_UNIQUE_KEYWORD keyword, int activeRound, bool onlyMainKeyword) { return default; }
public bool IsMaxStackIfAddedValue(BUFF_UNIQUE_KEYWORD keyword, int activeRound, bool onlyMainKeyword, int addedValue) { return default; }
public void DestroyRandomNegativeBuff(BATTLE_EVENT_TIMING timing, int cnt = 1) { }
public void DestroyRandomNegativeSinBuff(BATTLE_EVENT_TIMING timing, int cnt = 1) { }
public BuffInfo GetRandomBuff(BUF_TYPE buffType, Il2CppSystem.Nullable<bool> canBeDespelled = null) { return default; }
public List<BuffInfo> GetBuffList(BUF_TYPE buffType, bool canBeDespelled) { return default; }
public virtual bool IsAllowedToGiveBuff(BUFF_UNIQUE_KEYWORD keyword, ABILITY_SOURCE_TYPE abilitySrcType, int activeRound = -1, BattleActionModel actionOrNull = null) { return default; }
public void OnFailedToGetBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull) { }
public virtual void OnFailedToGiveBuff(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
public bool HasActivatedChangePanicTypeBuff(int activeRound = -1) { return default; }
public void CheckLoseBuffStackAndTurn(BuffInfo info, ref int loseStack, ref int loseTurn, BATTLE_EVENT_TIMING timing) { }
public void OnBlockGivingBuff(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, CoinModel coinOrNull = null, Il2CppSystem.Nullable<bool> isCritical = null) { }
public bool BlockLoseBuffByReactWithAction(BattleActionModel action, BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<bool> isCritical) { return default; }
public bool BlockLoseBuffStack(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { return default; }
public bool BlockLoseBuffTurn(BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { return default; }
public Il2CppSystem.Nullable<int> OverwriteMaxBuffStack(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public Il2CppSystem.Nullable<int> OverwriteMaxBuffTurn(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetInitBuffMaxStackAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetInitBuffMaxTurnAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetResourceBuffMaxStackAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public int GetResourceBuffMaxTurnAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual int GetTakeBuffTurnAdder(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD buf, int originalStack, int originalTurn, BATTLE_EVENT_TIMING timing) { return default; }
public int GetTakeBuffTurnAdderOtherUnit(BattleUnitModel taker, BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, int originalTurn, BATTLE_EVENT_TIMING timing) { return default; }
public virtual int GetMaxBuffTurnAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual int GetMaxBuffStackAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual int GetTakeBuffAttributeDamageAdder(int dmg, ATTRIBUTE_TYPE type, BUFF_UNIQUE_KEYWORD keyword) { return default; }
public void OnUseBuffStackBySkill(BattleActionModel action, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, BATTLE_EVENT_TIMING timing) { }
public void OnUseBuffTurnBySkill(BattleActionModel action, BUFF_UNIQUE_KEYWORD bufKeyword, int turn, BATTLE_EVENT_TIMING timing) { }
public void BeforeUseBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public void OnUseBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public void CheckBuffTrigger<T>(BattleUnitModel triggeredUnit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, [Optional] Il2CppArrayBase<T> args) { }
public void OnGiveBuffTrigger(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
public void RightBeforeLosingBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public virtual int GetGiveBuffStackAdder(BattleActionModel action, SkillModel skill, CoinModel coinOrNull, BattleUnitModel target, BUFF_UNIQUE_KEYWORD buf, int currentStack, int currentTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { return default; }
public int GetUseBuffTurnAdder(BattleActionModel action, SkillModel skill, int turn, BUFF_UNIQUE_KEYWORD buf) { return default; }
public virtual int GetGiveBuffTurnAdder(BattleActionModel action, SkillModel skill, CoinModel coinOrNull, BattleUnitModel target, BUFF_UNIQUE_KEYWORD buf, int currentStack, int currentTurn, BATTLE_EVENT_TIMING timing) { return default; }
public virtual int GetTakeBuffStackAdder(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD buf, int originStack, int originTurn, BATTLE_EVENT_TIMING timing) { return default; }
public virtual float GetTakeBuffStackMultiplier(SkillModel skill, BUFF_UNIQUE_KEYWORD buf) { return default; }
public virtual float GetTakeBuffTurnMultiplier(SkillModel skill, BUFF_UNIQUE_KEYWORD buf) { return default; }
public void UpdateMaxStackAndTurn(BUFF_UNIQUE_KEYWORD keyword) { }
public virtual float GetSinBuffDamageMultiplier(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual int GetSinBuffDamageAdder(int dmg, BUFF_UNIQUE_KEYWORD keyword) { return default; }
public bool IgnoreSinBuffHpDamage(BUFF_UNIQUE_KEYWORD keyword, int dmg, bool isForeced, BATTLE_EVENT_TIMING timing) { return default; }
public void OnIgnoreSinBuffHpDamage(BUFF_UNIQUE_KEYWORD keyword, int dmg, bool isForeced, BATTLE_EVENT_TIMING timing) { }
public void OnLoseSinBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
public bool CheckUnitGivingBuffCategory(BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { return default; }
public bool CheckUnitGivingBuffKeyword(BUFF_UNIQUE_KEYWORD keyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { return default; }
public bool CheckSkillGivingBuffCategory(BattleActionModel action, BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { return default; }
public bool CheckSkillGivingBuff(BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { return default; }
public virtual bool IsBlockingSinkingBuffEffectReact(int stack, int turn, BattleActionModel attackerAction, CoinModel attackerCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
public virtual bool IsBlockingTargetSinkingBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
public virtual bool IsBlockingBurstBuffEffectReact(int stack, int turn, BattleActionModel attackerActionOrNull, CoinModel attackerCoinOrNull, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
public virtual bool IsBlockingTargetBurstBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
public int GetBuffStackGainedThisTurn(BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual List<BossRaidBuffFormat> GetBossRaidBuffFormatList() { return default; }
public virtual List<BossRaidShieldFormat> GetBossRaidShieldFormatList() { return default; }
#endregion

// Passives, Abilities & EGO
public void OnActivateAbility(string key) { }
public bool CheckAbilityActivateCount(string key, int maxCnt) { return default; }
public void AddReadyEgoPassive(int egoId) { }
public void UpdatePassiveState() { }
public bool HasPassive(int id) { return default; }
public virtual void ActivateEgoPassive(int egoId) { }
public virtual void OnActivateEgoPassive(EgoPassiveModel passive) { }
public List<PassiveModel> GetPassiveList() { return default; }
public List<PassiveModel> GetAllActivatedPassives() { return default; }
public List<PassiveModel> GetAllActivatedNormalPassives() { return default; }
public List<PassiveModel> GetAllActivatedEgoPassive() { return default; }
public PassiveAbility GetPassiveAbility<T>(bool isOnlyActivate = false) { return default; }
public bool IsPassiveActive(int id) { return default; }
public void AddPassive(int id) { }
public List<SystemAbility> GetActivatedSystemAbilities() { return default; }
public void DestroyAbility(SYSTEM_ABILITY_KEYWORD keyword) { }
public SystemAbility AddAbilityThisRound(SYSTEM_ABILITY_KEYWORD keyword, int stack, int turn = 1) { return default; }
public SystemAbility AddAbilityNextRound(SYSTEM_ABILITY_KEYWORD keyword, int stack, int turn = 1) { return default; }
public SystemAbility AddSupporterAbilityThisRound(SupporterPassiveModel passive, SYSTEM_ABILITY_KEYWORD keyword, int stack, int turn) { return default; }
public SystemAbility AddSupporterAbilityNextRound(SupporterPassiveModel passive, SYSTEM_ABILITY_KEYWORD keyword, int stack, int turn) { return default; }
public SystemAbility GetLastActivatedAbility(SYSTEM_ABILITY_KEYWORD keyword) { return default; }
public SystemAbility GetLastReadyAbility(SYSTEM_ABILITY_KEYWORD keyword) { return default; }
public List<SystemAbility> GetAllActivatedAbilityList() { return default; }
public List<SupporterPassiveModel> GetAffectedSupporterPassiveModels() { return default; }
public List<SupporterAbility> GetAffectedSupporterAbility() { return default; }
public int GetSystemAbilityStack(SYSTEM_ABILITY_KEYWORD keyword) { return default; }
public bool HasAbility(SYSTEM_ABILITY_KEYWORD keyword) { return default; }
public List<DungeonAbility> GetAllActivatedDungeonAbilites() { return default; }
public void ActivateEgoGiftAbilityWithTiming(EGOGiftAbility ability, BATTLE_EVENT_TIMING timing) { }
public List<DungeonAbility> GetAllActiveEgoGiftAbilites() { return default; }
public bool OverlapAbility(string abilityType, BATTLE_EVENT_TIMING timing) { return default; }
public void OnBeforeUseBloodDinner(BattleActionModel action, ActionAbilityBase ability, BATTLE_EVENT_TIMING timing) { }
public virtual bool TryGetUnitScriptByType<T>(out T script) where T : UnitScriptBase { return default; }
public virtual int GetMentalSystemResultIncreaseAdder() { return default; }
public virtual float GetMentalSystemResultIncreaseMultiplier(BASE_MENTAL_CONDITION keyword) { return default; }
public virtual int GetMentalSystemResultDecreaseAdder() { return default; }
public virtual float GetMentalSystemResultDecreaseMultiplier(BASE_MENTAL_CONDITION keyword) { return default; }
public int GetLowMoraleCondition() { return default; }
public int GetPanicCondition() { return default; }
public void CheckPanicTypeBuff() { }
public PANIC_TYPE CheckPanicType(out BUFF_UNIQUE_KEYWORD keyword) { return default; }
public PANIC_TYPE GetOverwritePanicType(out BUFF_UNIQUE_KEYWORD keyword) { return default; }
public virtual bool CanOverwritePanicType() { return default; }
public void LowMorale(BATTLE_EVENT_TIMING timing) { }
public void Panic(BATTLE_EVENT_TIMING timing) { }
public void RecoverLowMoraleState() { }
public void RecoverPanicState() { }
public void OnLowMorale(BATTLE_EVENT_TIMING timing) { }
public void OnPanic(BATTLE_EVENT_TIMING timing) { }
public void OnPanicOrLowMorale(PANIC_LEVEL level, BATTLE_EVENT_TIMING timing) { }
public void OnErosionState(BATTLE_EVENT_TIMING timing) { }
public void OnMentalCollapse() { }
public float GetEgoErodeRate(BattleEgoModel egoModel, bool isExpected = false, bool isExpectedOverClock = false) { return default; }
public void CheckMentalCollapse() { }
public void MentalCollapse() { }
public void CheckErosionOrDefaultPanic(BATTLE_EVENT_TIMING timing) { }
public void ReservateErosionNextCheck() { }
public void RecoverReservationToErodeNextCheck() { }
public bool CheckEgoErosionActivated(BattleActionModel action, bool isDefaultEgo) { return default; }
public virtual void UseEgo(BattleEgoModel ego, [In] ref int EGO_SKILL_ID) { }
public void SetErodedEgo(BattleEgoModel ego) { }
public void ResetErodedEgo() { }
public BattleEgoModel GetLastUsedEgo() { return default; }
public BattleEgoModel GetLatestUsedNonDefaultEgoModel() { return default; }
public List<BattleEgoModel> GetEgoModelList() { return default; }
public BattleEgoModel GetEgoModel(int skillID) { return default; }
public int GetEgoResourceAdder(ATTRIBUTE_TYPE type, int originValue) { return default; }
public bool CanGetEgoStockAfterUsingSkill() { return default; }
public int GetMpUsageByEgoAdder(int originUsage, BattleActionModel actionNullable = null, BattleEgoModel egoModelNullable = null, bool isOverclock = false) { return default; }
public int GetAttributeUseCostAdderByAttributeStock(UnitSinModel sinModel, ATTRIBUTE_TYPE type, int originCost, bool isOverClock) { return default; }
public virtual void UseMpEgo(int value) { }
public void ChangeCanTeamKillOnErosion(ref bool canTeamKill) { }
public virtual void CheckMentalState(BATTLE_EVENT_TIMING timing) { }
#endregion

#region Visuals, UI & Logging
public virtual void OnAddUnitView_BeforeStage(BattleUnitView view) { }
public virtual void OnAddUnitView(BattleUnitView view) { }
public Sprite GetPortraitSprite() { return default; }
public void GetPortraitSpriteAsync(Il2CppSystem.Action<Sprite> onLoadAsset) { }
public virtual Sprite GetNormalProfileSprite(bool isGacksung = false) { return default; }
public void GetNormalProfileSpriteAsync(Il2CppSystem.Action<Sprite> onLoadAsset, bool isGacksung = false) { }
public Sprite GetNormalInfoSprite(bool isGackSung = false) { return default; }
public void GetNormalInfoSpriteAsync(Il2CppSystem.Action<Sprite> onLoadAsset, bool isGacksung = false) { }
public void SetOverrideAppearanceID(string id) { }
public virtual string GetAppearanceID() { return default; }
public string GetOriginalAppearanceID() { return default; }
public int GetOriginUnitViewID() { return default; }
public void AddTriggeredData(AbilityTriggeredData typoLog) { }
public List<AbilityTriggeredData> GetTypoLogList(BATTLE_EVENT_TIMING timing) { return default; }
public void ClearTriggeredDataList(BATTLE_EVENT_TIMING timing) { }
public BattlerModelLog GetLog() { return default; }
public virtual bool IsShowExpectedAttackDmgMultiplier() { return default; }
public virtual bool IsShowExpectedTakeDmgMultiplier(BattleActionModel attackerAction) { return default; }
}

public class StageController : Singleton<StageController>
{
    // Nested Classes
    [System.Serializable]
    [ObfuscatedName("StageController+<>c")]
    public sealed class __c : Il2CppSystem.Object
    {
        // Fields
        private static readonly System.IntPtr NativeFieldInfoPtr___9;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__127_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__139_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__140_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__140_1;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__BeforeCompleteCommand_b__127_0_Internal_Boolean_SinActionModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__EndStage_b__139_0_Internal_Boolean_BattleUnitModel_Abnormality_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetBattleResultState_b__140_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetBattleResultState_b__140_1_Internal_Boolean_BattleUnitModel_0;

        // Properties
        public static __c __9 { get; set; }
        public static Il2CppSystem.Predicate<SinActionModel> __9__127_0 { get; set; }
        public static Il2CppSystem.Predicate<BattleUnitModel_Abnormality> __9__139_0 { get; set; }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__140_0 { get; set; }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__140_1 { get; set; }

        // Methods
        public __c() { }
        public bool _BeforeCompleteCommand_b__127_0(SinActionModel x) { return default; }
        public bool _EndStage_b__139_0(BattleUnitModel_Abnormality x) { return default; }
        public bool _GetBattleResultState_b__140_0(BattleUnitModel x) { return default; }
        public bool _GetBattleResultState_b__140_1(BattleUnitModel x) { return default; }
        public __c(System.IntPtr pointer) : base(pointer) { }
    }

    [ObfuscatedName("StageController+<>c__DisplayClass191_0")]
    public sealed class __c__DisplayClass191_0 : Il2CppSystem.Object
    {
        // Fields
        private static readonly System.IntPtr NativeFieldInfoPtr_id;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__DistinctResistData_b__0_Internal_Boolean_PartResistFormat_0;

        // Properties
        public int id { get; set; }

        // Methods
        public __c__DisplayClass191_0() { }
        public bool _DistinctResistData_b__0(PartResistFormat x) { return default; }
        public __c__DisplayClass191_0(System.IntPtr pointer) : base(pointer) { }
    }

    // Fields
    private static readonly System.IntPtr NativeFieldInfoPtr__IsContinuedStage_k__BackingField;
    private static readonly System.IntPtr NativeFieldInfoPtr__damageStatisticsForContinue;
    private static readonly System.IntPtr NativeFieldInfoPtr__dataCollection;
    private static readonly System.IntPtr NativeFieldInfoPtr__isForcedToEnd;
    private static readonly System.IntPtr NativeFieldInfoPtr__forceEndType;
    private static readonly System.IntPtr NativeFieldInfoPtr__battlePassFormat;
    private static readonly System.IntPtr NativeFieldInfoPtr__isAllowedPlayerAction;
    private static readonly System.IntPtr NativeFieldInfoPtr_MAX_ROUND;
    private static readonly System.IntPtr NativeFieldInfoPtr__battlePhaseManager;
    private static readonly System.IntPtr NativeFieldInfoPtr__battleRunLogManager;
    private static readonly System.IntPtr NativeFieldInfoPtr__abilityLogManager;
    private static readonly System.IntPtr NativeFieldInfoPtr__batonPassManager;
    private static readonly System.IntPtr NativeFieldInfoPtr__danteAbilityManager;
    private static readonly System.IntPtr NativeFieldInfoPtr__phase;
    private static readonly System.IntPtr NativeFieldInfoPtr__prevPhaseBeforeWaiting;
    private static readonly System.IntPtr NativeFieldInfoPtr__currentRound;
    private static readonly System.IntPtr NativeFieldInfoPtr__stageModel;
    private static readonly System.IntPtr NativeFieldInfoPtr__ContinueStaticData_k__BackingField;
    private static readonly System.IntPtr NativeFieldInfoPtr__waveCount;
    private static readonly System.IntPtr NativeFieldInfoPtr__isProduceWait;
    private static readonly System.IntPtr NativeFieldInfoPtr__isProduceRound;
    private static readonly System.IntPtr NativeFieldInfoPtr__isForcedSkipBattlePhase;
    private static readonly System.IntPtr NativeFieldInfoPtr__elapseTime;
    private static readonly System.IntPtr NativeFieldInfoPtr__elapseWait;
    private static readonly System.IntPtr NativeFieldInfoPtr__firstRoundInWave_ForAlly;
    private static readonly System.IntPtr NativeFieldInfoPtr__firstRoundInWave_ForEnemy;
    private static readonly System.IntPtr NativeFieldInfoPtr__isInitialized;
    private static readonly System.IntPtr NativeFieldInfoPtr__saveFile;
    private static readonly System.IntPtr NativeFieldInfoPtr__isTutorialPause;
    private static readonly System.IntPtr NativeFieldInfoPtr__battleLogger;
    private static readonly System.IntPtr NativeFieldInfoPtr__currentMapName;
    private static readonly System.IntPtr NativeFieldInfoPtr__isFirstRoundOnWave;
    private static readonly System.IntPtr NativeFieldInfoPtr__isEndWave;
    private static readonly System.IntPtr NativeFieldInfoPtr__IsBossRaid_k__BackingField;
    private static readonly System.IntPtr NativeFieldInfoPtr__CoinStatusManager_k__BackingField;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleMapManager_Private_BattleMapManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_Phase_Public_get_STAGE_PHASE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_StageType_Public_get_STAGE_BATTLE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IncludeBoss_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_LobotomyStageType_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_LORStageType_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_set_IsContinuedStage_Private_set_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsContinuedStage_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_DamageStatisticsForContinue_Public_get_ListedDict_2_Int32_DamageStatisticPerUnit_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDataCollection_Public_InBattleDataCollection_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsWin_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ForceToDoNotEndWave_Private_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsForcedToEnd_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsTutorial_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsDungeonOn_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleRunLogManager_Public_BattleRunLogManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_DanteAbilityManager_Public_get_DanteAbilityManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_StageModel_Public_get_StageModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_set_ContinueStaticData_Private_set_Void_ContinueStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_ContinueStaticData_Public_get_ContinueStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsProduceWait_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsProduceRound_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsBossRaid_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_set_IsBossRaid_Private_set_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsStageUseAssistantInfoUnlockSystem_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearTemporaryResources_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitStageModel_Public_Void_StageStaticData_STAGE_TYPE_List_1_AbnormalityUnlockInformationFormat_Boolean_PlayerUnitFormation_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartStageController_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitStage_Public_Void_IBattleStartData_PlayerUnitFormation_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndBattlePhaseForcely_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndStageForcely_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RetryStage_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndStageForcely_NormalEnd_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndStage_BossRaidTimeUp_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BuildCurrentBossRaidData_Private_Dictionary_2_Int32_BossRaidFormerEnemyData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleSavedData_Public_IBattleSavedState_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SyncEnemyDataByBossRaid_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageGiveUp_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitMap_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeMap_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckEqualNextMap_Public_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitTeamPositions_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Void_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckContinueStageConfirmByUser_Private_Boolean_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ContinueStage_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndWavePhase_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartWaiting_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Wait_Private_Void_STAGE_PHASE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentReadyUnitCount_Public_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetReadyNumber_Public_Boolean_UNIT_FACTION_Int32_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalReadyNumber_Public_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartStage_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartWave_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartRound_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartRoundAfterAbnormalityChoice_Init_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartRoundAfterAbnormalityChoice_UI_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_WaitCommand_UI_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAllowedToPointEnterPortrait_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAllowedToAutoTarget_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAllowedToDisplaySkillInfo_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SortSupportUnitModels_Public_Int32_SupportUnitModel_SupportUnitModel_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieUnit_Public_Void_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetStartActionSlotAdder_Public_Int32_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetNewBattleUnitInstanceIDs_Public_List_1_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetNewSupporterUnitCharacterIDs_Public_List_1_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetReturnBattleUnitInstanceIDs_Public_List_1_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearLogs_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AfterStartRound_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnitModel_Public_Void_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnitPart_Public_Void_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ShouldStartBattleImmediately_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasTargetableUnit_Private_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CompleteCommand_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeCompleteCommand_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_StartBattlePhase_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBattleActionPhase_Private_Boolean_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndBattleActionPhase_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeEndRound_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndRound_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWaitEndRound_Private_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_NextWave_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndWave_Private_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_isNextWaveStep_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_isCanNextWave_Public_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AfterEndWave_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EndStage_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleResultState_Public_BATTLE_RESULT_STATE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ForceToDoNotEndGame_Private_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetReadyUnitCount_Public_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsMaxRound_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsFirstRound_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxRound_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsBatonPassOn_Public_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanReturnFromRetreat_Public_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAllyUnits_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitModelFactory_Public_BattleUnitModelFactory_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupportUnits_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemyWave_Private_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAllSubEnemyDataByEnemy_Public_List_1_EnemyDataByStage_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetWaveSubEnemyData_Public_List_1_EnemyDataByStage_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentWave_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentWaveIndex_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentRound_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ResetElapseTime_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsActiveAbChoice_Private_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAbnormalityBattle_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetProduceWait_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetProduceWaitAndStory_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetIsPause_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetIsPause_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetTutorialPause_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsTutorialPause_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetProduceRound_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateBattleRunLog_Public_BattleRunLog_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleRunLog_Public_BattleRunLog_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasActionInThisRound_Public_Boolean_BattleUnitView_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetAbilityLog_Public_Void_Int32_Int32_BATTLE_EVENT_TIMING_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAbiltyLogManager_Public_AbilityLogManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearLog_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearRunLogList_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearAbilityLogList_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearRoundStartAfterEvent_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateBuffAbilityLogBySystem_Public_Void_BattleUnitModel_BATTLE_EVENT_TIMING_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnUnit_Public_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRetreatUnit_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRevivedUnit_Public_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddForceGiveBuffOnRoundEndTypo_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Boolean_Boolean_BUF_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateHpHealLogBySystem_Public_Void_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateMpHealLogBySystem_Public_Void_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRoundStartLog_Public_List_1_AbilityLog_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRoundEndLog_Public_List_1_AbilityLog_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleStartLog_Public_List_1_AbilityLog_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAbilityLogList_Public_HashSet_1_AbilityTriggeredData_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAbilityLogListByIndex_Public_HashSet_1_AbilityTriggeredData_Int32_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAllowedPlayerAction_Public_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetServerKilllCount_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SaveKilllCountInThisBattle_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_DistinctResistData_Private_List_1_PartResistFormat_List_1_PartResistFormat_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckInput_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSaveData_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSaveData_Public_SaveDataForEach_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSaveDataInBattle_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBoolsInSaveData_Public_List_1_Boolean_BattleUnitModel_Abnormality_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasBoolData_Public_Boolean_BattleUnitModel_Abnormality_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBool_Public_Boolean_BattleUnitModel_Abnormality_Int32_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SaveBool_Public_Void_BattleUnitModel_Abnormality_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasWaitingShadowEnemy_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetUserSelectionState_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsFirstRoundOnWave_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsEndWave_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRetryResult_Public_IRetryResult_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_set_CoinStatusManager_Private_set_Void_CoinStatusManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_CoinStatusManager_Public_get_CoinStatusManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitializeCoinStatusManager_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ReleaseCoinStatusManager_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddBattleAction_Public_Void_SinActionModel_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRemoveBattleAction_Public_Void_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAssistantSkillUnlocked_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAssistantPassiveUnlocked_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndActBossBattleStartTypo_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndDanteAbilityProduce_Public_Void_SEPIRA_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsContinuousMineStage_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanCreateEnemyUnit_Public_Boolean_UnitStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetReadyForFinalDuel_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsReadyForFinalDuel_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Properties
    public bool _IsContinuedStage_k__BackingField { get; set; }
    public ListedDict<int, DamageStatisticPerUnit> _damageStatisticsForContinue { get; set; }
    public InBattleDataCollection _dataCollection { get; set; }
    public bool _isForcedToEnd { get; set; }
    public BATTLE_FORCE_END_TYPES _forceEndType { get; set; }
    public BattlePassParameterFormat _battlePassFormat { get; set; }
    public bool _isAllowedPlayerAction { get; set; }
    public static int MAX_ROUND { get; set; }
    public BattlePhaseManager _battlePhaseManager { get; set; }
    public BattleRunLogManager _battleRunLogManager { get; set; }
    public AbilityLogManager _abilityLogManager { get; set; }
    public BatonPassManager _batonPassManager { get; set; }
    public DanteAbilityManager _danteAbilityManager { get; set; }
    public STAGE_PHASE _phase { get; set; }
    public STAGE_PHASE _prevPhaseBeforeWaiting { get; set; }
    public ObscuredInt _currentRound { get; set; }
    public StageModel _stageModel { get; set; }
    public ContinueStaticData _ContinueStaticData_k__BackingField { get; set; }
    public int _waveCount { get; set; }
    public bool _isProduceWait { get; set; }
    public bool _isProduceRound { get; set; }
    public bool _isForcedSkipBattlePhase { get; set; }
    public float _elapseTime { get; set; }
    public float _elapseWait { get; set; }
    public bool _firstRoundInWave_ForAlly { get; set; }
    public bool _firstRoundInWave_ForEnemy { get; set; }
    public bool _isInitialized { get; set; }
    public SaveDataInBattle _saveFile { get; set; }
    public bool _isTutorialPause { get; set; }
    public IBattleLoggerForServer _battleLogger { get; set; }
    public string _currentMapName { get; set; }
    public bool _isFirstRoundOnWave { get; set; }
    public bool _isEndWave { get; set; }
    public bool _IsBossRaid_k__BackingField { get; set; }
    public CoinStatusManager _CoinStatusManager_k__BackingField { get; set; }
    public STAGE_PHASE Phase { get; }
    public STAGE_BATTLE_TYPE StageType { get; }
    public int IncludeBoss { get; }
    public int LobotomyStageType { get; }
    public int LORStageType { get; }
    public bool IsContinuedStage { get; set; }
    public ListedDict<int, DamageStatisticPerUnit> DamageStatisticsForContinue { get; }
    public bool IsWin { get; }
    public bool IsForcedToEnd { get; }
    public bool IsTutorial { get; }
    public bool IsDungeonOn { get; }
    public DanteAbilityManager DanteAbilityManager { get; }
    public StageModel StageModel { get; }
    public ContinueStaticData ContinueStaticData { get; set; }
    public bool IsProduceWait { get; }
    public bool IsProduceRound { get; }
    public bool IsBossRaid { get; set; }
    public bool IsStageUseAssistantInfoUnlockSystem { get; }
    public CoinStatusManager CoinStatusManager { get; set; }

    // Methods
    public BattleMapManager GetBattleMapManager() { return default; }
    public InBattleDataCollection GetDataCollection() { return default; }
    public bool ForceToDoNotEndWave() { return default; }
    public BattleRunLogManager GetBattleRunLogManager() { return default; }
    public virtual void RandomizeCryptoKey() { }
    public void Clear() { }
    public void ClearTemporaryResources(bool collectGC = true) { }
    public void InitStageModel(StageStaticData stageInfo, STAGE_TYPE stageType, List<AbnormalityUnlockInformationFormat> records, bool isCleared, PlayerUnitFormation formation, int stageProgressCount = 1) { }
    public void StartStageController() { }
    public void InitStage(IBattleStartData startData, PlayerUnitFormation formation, bool isCleared, bool isSandbox = false) { }
    public void EndBattlePhaseForcely(bool value) { }
    public void EndStageForcely() { }
    public void RetryStage() { }
    public void EndStageForcely_NormalEnd() { }
    public void EndStage_BossRaidTimeUp() { }
    public Dictionary<int, BossRaidFormerEnemyData> BuildCurrentBossRaidData() { return default; }
    public IBattleSavedState GetBattleSavedData() { return default; }
    public void SyncEnemyDataByBossRaid() { }
    public void OnStageGiveUp() { }
    public void InitMap() { }
    public void ChangeMap() { }
    public bool CheckEqualNextMap(bool isWaveEnd) { return default; }
    public void InitTeamPositions() { }
    public void FixedUpdate(float fixedDeltaTime) { }
    public bool CheckContinueStageConfirmByUser(out bool continueStage) { continueStage = default; return default; }
    public void ContinueStage() { }
    public void EndWavePhase() { }
    public void StartWaiting() { }
    public void Wait(STAGE_PHASE prevPhase) { }
    public int GetCurrentReadyUnitCount(UNIT_FACTION faction) { return default; }
    public bool GetReadyNumber(UNIT_FACTION faction, int characterID, ref int countedNumber) { return default; }
    public int GetTotalReadyNumber(UNIT_FACTION faction) { return default; }
    public void StartStage() { }
    public void StartWave() { }
    public void StartRound() { }
    public void StartRoundAfterAbnormalityChoice_Init() { }
    public void StartRoundAfterAbnormalityChoice_UI() { }
    public void WaitCommand_UI() { }
    public bool IsAllowedToPointEnterPortrait() { return default; }
    public bool IsAllowedToAutoTarget() { return default; }
    public bool IsAllowedToDisplaySkillInfo() { return default; }
    public int SortSupportUnitModels(SupportUnitModel x, SupportUnitModel y, UNIT_FACTION faction) { return default; }
    public void OnDieUnit(BattleUnitModel deadUnit, BattleUnitModel killerOrNull, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public int GetStartActionSlotAdder(BattleUnitModel unit, bool isInitUnit) { return default; }
    public List<int> GetNewBattleUnitInstanceIDs(UNIT_FACTION faction) { return default; }
    public List<int> GetNewSupporterUnitCharacterIDs(UNIT_FACTION faction) { return default; }
    public List<int> GetReturnBattleUnitInstanceIDs(UNIT_FACTION faction) { return default; }
    public void ClearLogs() { }
    public void AfterStartRound() { }
    public void OnAddUnitModel(BattleUnitModel unit) { }
    public void OnAddUnitPart(BattleUnitModel part) { }
    public bool ShouldStartBattleImmediately() { return default; }
    public bool HasTargetableUnit(UNIT_FACTION faction) { return default; }
    public void CompleteCommand() { }
    public void BeforeCompleteCommand() { }
    public void StartBattlePhase() { }
    public bool UpdateBattleActionPhase(float fixedDeltaTime) { return default; }
    public void EndBattleActionPhase() { }
    public void BeforeEndRound() { }
    public void OnEndRound() { }
    public bool OnWaitEndRound() { return default; }
    public void NextWave() { }
    public bool EndWave() { return default; }
    public bool isNextWaveStep() { return default; }
    public bool isCanNextWave(bool isWaveEndAfter = false) { return default; }
    public void AfterEndWave() { }
    public void EndStage() { }
    public BATTLE_RESULT_STATE GetBattleResultState() { return default; }
    public bool ForceToDoNotEndGame(UNIT_FACTION faction) { return default; }
    public int GetReadyUnitCount(UNIT_FACTION faction) { return default; }
    public bool IsMaxRound() { return default; }
    public bool IsFirstRound() { return default; }
    public int GetMaxRound() { return default; }
    public bool IsBatonPassOn(UNIT_FACTION faction) { return default; }
    public bool CanReturnFromRetreat(UNIT_FACTION faction) { return default; }
    public void CreateAllyUnits() { }
    public BattleUnitModelFactory GetUnitModelFactory() { return default; }
    public void CreateSupportUnits() { }
    public bool CreateEnemyWave(int waveIndex) { return default; }
    public List<EnemyDataByStage> GetAllSubEnemyDataByEnemy() { return default; }
    public List<EnemyDataByStage> GetWaveSubEnemyData(int waveIndex) { return default; }
    public int GetCurrentWave() { return default; }
    public int GetCurrentWaveIndex() { return default; }
    public int GetCurrentRound() { return default; }
    public void ResetElapseTime() { }
    public bool IsActiveAbChoice() { return default; }
    public bool IsAbnormalityBattle() { return default; }
    public void SetProduceWait() { }
    public bool GetProduceWaitAndStory() { return default; }
    public bool GetIsPause() { return default; }
    public void SetIsPause(bool pause) { }
    public void SetTutorialPause(bool isPause) { }
    public bool IsTutorialPause() { return default; }
    public void SetProduceRound(bool value) { }
    public BattleRunLog CreateBattleRunLog() { return default; }
    public BattleRunLog GetBattleRunLog(int runLogID) { return default; }
    public bool HasActionInThisRound(BattleUnitView view) { return default; }
    public void SetAbilityLog(int runLoginstanceID, int instanceID, BATTLE_EVENT_TIMING timing, int idx = -1) { }
    public AbilityLogManager GetAbiltyLogManager() { return default; }
    public void ClearLog() { }
    public void ClearRunLogList() { }
    public void ClearAbilityLogList() { }
    public void ClearRoundStartAfterEvent() { }
    public void CreateBuffAbilityLogBySystem(BattleUnitModel target, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, bool isSinBuff, bool isCountableBuff) { }
    public void OnReturnUnit(BattleUnitModel target, BATTLE_EVENT_TIMING timing) { }
    public void OnRetreatUnit(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public void OnRevivedUnit(BattleUnitModel target, BATTLE_EVENT_TIMING timing) { }
    public void AddForceGiveBuffOnRoundEndTypo(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, bool isSinBuff, bool isCountableBuff, BUF_TYPE type) { }
    public void CreateHpHealLogBySystem(int value, int targetInstanceID, BATTLE_EVENT_TIMING timing) { }
    public void CreateMpHealLogBySystem(int value, int targetInstanceID, BATTLE_EVENT_TIMING timing) { }
    public List<AbilityLog> GetRoundStartLog() { return default; }
    public List<AbilityLog> GetRoundEndLog() { return default; }
    public List<AbilityLog> GetBattleStartLog() { return default; }
    public HashSet<AbilityTriggeredData> GetAbilityLogList(int runLogInstanceID, int instanceID, BATTLE_EVENT_TIMING timing) { return default; }
    public HashSet<AbilityTriggeredData> GetAbilityLogListByIndex(int runLogInstanceID, int instanceID, int coinIdx, BATTLE_EVENT_TIMING timing) { return default; }
    public bool IsAllowedPlayerAction(bool withBefore = false) { return default; }
    public int GetServerKilllCount(int originTargetUnitID) { return default; }
    public int SaveKilllCountInThisBattle(int originTargetUnitID) { return default; }
    public List<PartResistFormat> DistinctResistData(List<PartResistFormat> partResistData) { return default; }
    public void CheckInput() { }
    public bool HasSaveData() { return default; }
    public SaveDataForEach GetSaveData(int index) { return default; }
    public void CreateSaveDataInBattle() { }
    public List<bool> GetBoolsInSaveData(BattleUnitModel_Abnormality abno) { return default; }
    public bool HasBoolData(BattleUnitModel_Abnormality abno) { return default; }
    public bool GetBool(BattleUnitModel_Abnormality abno, int index, out bool value) { value = default; return default; }
    public void SaveBool(BattleUnitModel_Abnormality abno, bool newBool) { }
    public bool HasWaitingShadowEnemy(int playerID) { return default; }
    public void SetUserSelectionState(bool state) { }
    public bool IsFirstRoundOnWave() { return default; }
    public bool IsEndWave() { return default; }
    public IRetryResult GetRetryResult() { return default; }
    public void InitializeCoinStatusManager() { }
    public void ReleaseCoinStatusManager() { }
    public void OnAddBattleAction(SinActionModel actorAction, SinActionModel targetActionNullable) { }
    public void OnRemoveBattleAction(SinActionModel actorAction) { }
    public bool IsAssistantSkillUnlocked(int skillId) { return default; }
    public bool IsAssistantPassiveUnlocked(int passiveId) { return default; }
    public void OnEndActBossBattleStartTypo() { }
    public void OnEndDanteAbilityProduce(SEPIRA sepira, int abilityId) { }
    public bool IsContinuousMineStage() { return default; }
    public bool CanCreateEnemyUnit(UnitStaticData unitData) { return default; }
    public void SetReadyForFinalDuel() { }
    public bool IsReadyForFinalDuel() { return default; }
    public StageController() { }
    public StageController(System.IntPtr pointer) : base(pointer) { }
}


public class BattleActionModel : Il2CppSystem.Object
{
    // Nested Structs and Classes
    public struct AutoCalculatedMinMaxValue
    {
        public int min;
        public int max;

        public AutoCalculatedMinMaxValue(int min, int max) { }
        public Il2CppSystem.Object BoxIl2CppObject() { return default; }
    }

    public class TargetDataDetail : Il2CppSystem.Object
    {
        public class TargetDataSet : Il2CppSystem.Object
        {
            public sealed class __c__DisplayClass11_0 : Il2CppSystem.Object
            {
                public SinActionModel targetSinAction { get; set; }
                public __c__DisplayClass11_0() { }
                public __c__DisplayClass11_0(System.IntPtr pointer) : base(pointer) { }
                public bool _GetCurrentOccupiedWeight_b__0(TargetSinActionData x) { return default; }
            }

            public sealed class __c__DisplayClass12_0 : Il2CppSystem.Object
            {
                public SinActionModel newMainTargetSinAction { get; set; }
                public __c__DisplayClass12_0() { }
                public __c__DisplayClass12_0(System.IntPtr pointer) : base(pointer) { }
                public bool _ChangeMainTargetSinAction_b__0(TargetSinActionData x) { return default; }
            }

            public sealed class __c__DisplayClass14_0 : Il2CppSystem.Object
            {
                public SinActionModel targetSinAction { get; set; }
                public __c__DisplayClass14_0() { }
                public __c__DisplayClass14_0(System.IntPtr pointer) : base(pointer) { }
                public bool _AddTargetSinAction_b__0(TargetSinActionData x) { return default; }
            }

            public sealed class __c__DisplayClass18_0 : Il2CppSystem.Object
            {
                public SinActionModel targetSinAction { get; set; }
                public __c__DisplayClass18_0() { }
                public __c__DisplayClass18_0(System.IntPtr pointer) : base(pointer) { }
                public bool _RemoveSubTargetSinAction_b__0(TargetSinActionData x) { return default; }
            }

            public sealed class __c__DisplayClass4_0 : Il2CppSystem.Object
            {
                public SinActionModel findTargetSinAction { get; set; }
                public __c__DisplayClass4_0() { }
                public __c__DisplayClass4_0(System.IntPtr pointer) : base(pointer) { }
                public bool _HasThisTargetSinAction_b__0(TargetSinActionData x) { return default; }
            }

            public TargetSinActionData _mainTarget { get; set; }
            public List<TargetSinActionData> _subTargetList { get; set; }

            public TargetDataSet() { }
            public TargetDataSet(System.IntPtr pointer) : base(pointer) { }

            public void Clear(BattleActionModel selfAction, bool returnPrevTarget) { }
            public bool HasMainTarget() { return default; }
            public bool HasThisTargetSinAction(SinActionModel findTargetSinAction) { return default; }
            public virtual bool HasBeenChangedTargetBy(BattleActionModel playerAction) { return default; }
            public SinActionModel GetMainTargetSinAction() { return default; }
            public BattleUnitModel GetMainTarget() { return default; }
            public List<SinActionModel> GetSubTargetSinActionList(bool isOverlap = false) { return default; }
            public List<SinActionModel> GetTargetSinActionList(bool isOverlap = false) { return default; }
            public int GetCurrentOccupiedWeight() { return default; }
            public int GetCurrentOccupiedWeight(SinActionModel targetSinAction) { return default; }
            public bool ChangeMainTargetSinAction(SinActionModel newMainTargetSinAction, BattleActionModel selfAction) { return default; }
            public void SetMainTargetSinAction(SinActionModel targetSinAction) { }
            public void AddTargetSinAction(SinActionModel targetSinAction) { }
            public void ActivateTargetSet(BattleActionModel selfAction) { }
            public void RemoveTargetConnection(BattleActionModel selfAction, bool returnPrevTarget) { }
            public void RemoveSubTargetSinAction(TargetSinActionData removeTargetData, BattleActionModel actionOrNull = null) { }
            public void RemoveSubTargetSinAction(SinActionModel targetSinAction) { }
            public void RemoveAllSubTarget(BattleActionModel action) { }
            public void RemoveMainTarget(BattleActionModel action) { }
            public void RemoveUntargetableTarget(BattleActionModel selfAction) { }
        }

        public TargetDataDetail() { }
        public TargetDataDetail(System.IntPtr pointer) : base(pointer) { }

        public void ClearCurrentTargetClear(BattleActionModel selfAction, bool returnPrevTarget) { }
        public virtual void ClearAllTargetData(BattleActionModel selfAction) { }
        public bool HasMainTarget() { return default; }
        public virtual bool HasOriginTarget() { return default; }
        public bool HasThisTargetSinAction(SinActionModel findTargetSinAction) { return default; }
        public bool HasBeenChangedCurrentTargetBy(BattleActionModel playerAction) { return default; }
        public virtual bool HasEverBeenChangedTargetBy(BattleActionModel oppositeAction) { return default; }
        public virtual TargetDataSet GetCurrentTargetSet() { return default; }
        public virtual TargetDataSet GetOriginTargetSet() { return default; }
        public SinActionModel GetMainTargetSinAction() { return default; }
        public BattleUnitModel GetMainTarget() { return default; }
        public List<SinActionModel> GetSubTargetSinActionList() { return default; }
        public List<SinActionModel> GetTargetSinActionList(bool isOverlap = false) { return default; }
        public BattleUnitModel GetOriginMainTarget() { return default; }
        public List<SinActionModel> GetOriginTargetSinActionList(bool isOverlap) { return default; }
        public int GetCurrentOccupiedWeight() { return default; }
        public int GetCurrentOccupiedWeight(SinActionModel targetSinAction) { return default; }
        public virtual bool ChangeMainTargetSinAction(BattleActionModel selfAction, SinActionModel newMainTargetSinAction, BattleActionModel oppositeAction, bool forcely) { return default; }
        public void AddTargetSinAction(SinActionModel targetSinAction) { }
        public virtual void ReadyOriginTargeting(BattleActionModel selfAction) { }
        public virtual void SetOriginTargetSinAction(BattleActionModel selfAction, List<SinActionModel> originTargetSinActions) { }
        public virtual void RemoveOneTargetSet(BattleActionModel selfAction, BattleActionModel oppositeAction) { }
        public virtual void RemoveAllSubTarget(BattleActionModel selfAction) { }
        public void RemoveUntargetableTarget(BattleActionModel selfAction) { }
    }

    public class TargetDataDetail_Assistant : TargetDataDetail_Ally
    {
        public TargetDataDetail_Assistant() { }
        public TargetDataDetail_Assistant(System.IntPtr pointer) : base(pointer) { }

        public override void SetOriginTargetSinAction(BattleActionModel selfAction, List<SinActionModel> originTargetSinActions) { }
        public void SetOriginTargetSetAsCurrentTargetSet() { }
    }

    public class TargetDataDetail_Ally : TargetDataDetail
    {
        public TargetDataSet _currentTargetSet { get; set; }
        public TargetDataSet _originTargetSet { get; set; }

        public TargetDataDetail_Ally() { }
        public TargetDataDetail_Ally(System.IntPtr pointer) : base(pointer) { }

        public override void ClearAllTargetData(BattleActionModel selfAction) { }
        public override void ReadyOriginTargeting(BattleActionModel selfAction) { }
        public override bool HasEverBeenChangedTargetBy(BattleActionModel oppositeAction) { return default; }
        public override bool HasOriginTarget() { return default; }
        public override TargetDataSet GetCurrentTargetSet() { return default; }
        public override TargetDataSet GetOriginTargetSet() { return default; }
        public override void SetOriginTargetSinAction(BattleActionModel selfAction, List<SinActionModel> originTargetSinActions) { }
        public override bool ChangeMainTargetSinAction(BattleActionModel selfAction, SinActionModel newMainTargetSinAction, BattleActionModel oppositeAction, bool forcely) { return default; }
        public override void RemoveOneTargetSet(BattleActionModel selfAction, BattleActionModel oppositeAction) { }
        public override void RemoveAllSubTarget(BattleActionModel selfAction) { }
    }

    public class TargetDataDetail_Enemy : TargetDataDetail
    {
        public class TargetDataSet_Enemy : TargetDataSet
        {
            public BattleActionModel _playerAction { get; set; }

            public TargetDataSet_Enemy(BattleActionModel playerAction = null) { }
            public TargetDataSet_Enemy(System.IntPtr pointer) : base(pointer) { }

            public override bool HasBeenChangedTargetBy(BattleActionModel playerAction) { return default; }
            public void ConnectTarget(BattleActionModel selfAction) { }
        }

        public sealed class __c__DisplayClass14_0 : Il2CppSystem.Object
        {
            public BattleActionModel oppositeAction { get; set; }
            public __c__DisplayClass14_0() { }
            public __c__DisplayClass14_0(System.IntPtr pointer) : base(pointer) { }
            public bool _RemoveOneTargetSet_b__0(TargetDataSet_Enemy x) { return default; }
        }

        public sealed class __c__DisplayClass5_0 : Il2CppSystem.Object
        {
            public BattleActionModel oppositeAction { get; set; }
            public __c__DisplayClass5_0() { }
            public __c__DisplayClass5_0(System.IntPtr pointer) : base(pointer) { }
            public bool _HasEverBeenChangedTargetBy_b__0(TargetDataSet_Enemy x) { return default; }
        }

        public List<TargetDataSet_Enemy> _targetStack { get; set; }

        public TargetDataDetail_Enemy(bool isReuseAction) { }
        public TargetDataDetail_Enemy(System.IntPtr pointer) : base(pointer) { }

        public override void ClearAllTargetData(BattleActionModel selfAction) { }
        public override void ReadyOriginTargeting(BattleActionModel selfAction) { }
        public override bool HasEverBeenChangedTargetBy(BattleActionModel oppositeAction) { return default; }
        public override bool HasOriginTarget() { return default; }
        public override TargetDataSet GetCurrentTargetSet() { return default; }
        public override TargetDataSet GetOriginTargetSet() { return default; }
        public void ConnectCurrentTargetSet(BattleActionModel selfAction) { }
        public void RemoveCurrentTargetConnection(BattleActionModel selfAction, bool returnPrevTarget) { }
        public void AddNewTargetSet(BattleActionModel selfAction, BattleActionModel playerAction = null) { }
        public override void SetOriginTargetSinAction(BattleActionModel selfAction, List<SinActionModel> originTargetSinActions) { }
        public override bool ChangeMainTargetSinAction(BattleActionModel selfAction, SinActionModel newMainTargetSinAction, BattleActionModel oppositeAction, bool forcely) { return default; }
        public override void RemoveOneTargetSet(BattleActionModel selfAction, BattleActionModel oppositeAction) { }
        public override void RemoveAllSubTarget(BattleActionModel selfAction) { }
    }

    public sealed class __c : Il2CppSystem.Object
    {
        public static __c __9 { get; set; }
        public static Il2CppSystem.Comparison<PrimeTargetData> __9__112_0 { get; set; }
        public static Il2CppSystem.Comparison<int> __9__112_1 { get; set; }
        public static Il2CppSystem.Comparison<EgoCorrosionSection> __9__117_0 { get; set; }
        public static Il2CppSystem.Predicate<SkillAbility> __9__211_0 { get; set; }

        public __c() { }
        public __c(System.IntPtr pointer) : base(pointer) { }

        public int _ExtractSortedPrimeTargetSinActionList_b__112_0(PrimeTargetData x, PrimeTargetData y) { return default; }
        public int _ExtractSortedPrimeTargetSinActionList_b__112_1(int x, int y) { return default; }
        public int _GetExpectedEgoErodeRate_b__117_0(EgoCorrosionSection s1, EgoCorrosionSection s2) { return default; }
        public bool _CheckExtractAbility_b__211_0(SkillAbility x) { return default; }
    }

    public sealed class __c__DisplayClass112_0 : Il2CppSystem.Object
    {
        public int findHash { get; set; }
        public __c__DisplayClass112_0() { }
        public __c__DisplayClass112_0(System.IntPtr pointer) : base(pointer) { }
        public bool _ExtractSortedPrimeTargetSinActionList_b__2(PrimeTargetData x) { return default; }
    }

    public sealed class __c__DisplayClass114_0 : Il2CppSystem.Object
    {
        public bool isDescending { get; set; }
        public __c__DisplayClass114_0() { }
        public __c__DisplayClass114_0(System.IntPtr pointer) : base(pointer) { }
        public int _SortSinActionList_b__0(SinActionModel x, SinActionModel y) { return default; }
    }

    public sealed class __c__DisplayClass115_0 : Il2CppSystem.Object
    {
        public BattleUnitModel model { get; set; }
        public __c__DisplayClass115_0() { }
        public __c__DisplayClass115_0(System.IntPtr pointer) : base(pointer) { }
        public bool _GetTargetableUnitList_b__0(BattleUnitModel x) { return default; }
    }

    public sealed class __c__DisplayClass116_0 : Il2CppSystem.Object
    {
        public bool isDescending { get; set; }
        public __c__DisplayClass116_0() { }
        public __c__DisplayClass116_0(System.IntPtr pointer) : base(pointer) { }
        public int _SortTargetSlots_b__0(SinActionModel x, SinActionModel y) { return default; }
    }

    public sealed class __c__DisplayClass116_1 : Il2CppSystem.Object
    {
        public float middleX { get; set; }
        public __c__DisplayClass116_0 field_Public___c__DisplayClass116_0_0 { get; set; }
        public __c__DisplayClass116_1() { }
        public __c__DisplayClass116_1(System.IntPtr pointer) : base(pointer) { }
        public int _SortTargetSlots_b__1(SinActionModel x, SinActionModel y) { return default; }
    }

    public sealed class __c__DisplayClass129_0 : Il2CppSystem.Object
    {
        public BattleUnitModel target { get; set; }
        public __c__DisplayClass129_0() { }
        public __c__DisplayClass129_0(System.IntPtr pointer) : base(pointer) { }
        public bool _AddAttackedTarget_b__0(BattleUnitModel x) { return default; }
    }

    public sealed class __c__DisplayClass193_0 : Il2CppSystem.Object
    {
        public BattleActionModel defenseAction { get; set; }
        public __c__DisplayClass193_0() { }
        public __c__DisplayClass193_0(System.IntPtr pointer) : base(pointer) { }
        public bool _CallTargetDefenseActionsByAttack_b__0(SubBattleLog_Behaviour x) { return default; }
    }

    // Static Properties
    public static int _DEF_CORRECTION { get; set; }
    public static float _OVER_CLOCK_CORRECTION { get; set; }
    public static float _MIN_DAMAGE_CORRECTION { get; set; }
    public static List<int> _sortedPrimeTargetKeyCache { get; set; }

    // Properties
    public UnitSinModel _sin { get; set; }
    public BattleUnitModel _model { get; set; }
    public SkillModel _skill { get; set; }
    public SkillModel _previousSkillBeforeChanged { get; set; }
    public bool _isDone { get; set; }
    public bool _isOneOnOneDuelState { get; set; }
    public BattleActionModel _oneOnOneDuelOpponentAction { get; set; }
    public bool _isDoneWithAction { get; set; }
    public int _skillPowerResultValue { get; set; }
    public bool _isReusedAction { get; set; }
    public int _reusedTimes { get; set; }
    public Il2CppSystem.Nullable<int> _originAttributeResonance { get; set; }
    public Il2CppSystem.Nullable<int> _originPerfectResonance { get; set; }
    public TargetDataDetail _targetDataDetail { get; set; }
    public BattleActionSystemAbilityDetail _systemAbilityDetail { get; set; }
    public List<BattleUnitModel> _realAttackedTargetList { get; set; }
    public SinActionModel _sinAction { get; set; }
    public Dictionary<int, AutoCalculatedMinMaxValue> _autoCalculatedValues { get; set; }
    public Dictionary<ATTRIBUTE_TYPE, int> _expectedToEarnMapForInit { get; set; }
    public Dictionary<ATTRIBUTE_TYPE, int> _expectedToEarnMap { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, Il2CppSystem.ValueTuple<int, int>> _usedBuffStackAndTurnDic { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, int> _usedStageBuffStackAndTurnDic { get; set; }
    public PairWithTargetUnitSinSet _calculatedAllExpectedDamageAbnormalityBattle { get; set; }
    public int _actionInstanceID { get; set; }
    public int _commanderInstanceID { get; set; }
    public int _orderedActionInstanceId { get; set; }
    public int _orderedActionActorInstanceId { get; set; }
    public int _reduction { get; set; }
    public bool _isActivatedSupportiveProtect { get; set; }
    public bool _isExtracted { get; set; }
    public Il2CppSystem.Action SkillAwakeAction { get; set; }

    public UnitSinModel Sin { get; }
    public BattleUnitModel Model { get; }
    public SkillModel Skill { get; }
    public bool IsDone { get; }
    public bool isDoneWithAction { get; }
    public int skillPowerResultValue { get; }
    public int ReusedTimes { get; }
    public SinActionModel SinAction { get; }
    public int ActionInstanceID { get; }
    public int CommanderInstanceID { get; }
    public int OrderedActionInstanceId { get; }
    public int OrderedActionActorInstanceId { get; }
    public bool IsExtracted { get; }

    // Constructors
    public BattleActionModel(UnitSinModel sin, BattleUnitModel model, SinActionModel parent, int commanderInstanceID = -1, SkillModel forcedSkill = null) { }
    public BattleActionModel(BattleActionModel origin) { }
    public BattleActionModel(BattleActionModel origin, bool canDuel) { }
    public BattleActionModel(BattleActionModel origin, SKILL_TARGET_TYPE targetType) { }
    public BattleActionModel(BattleActionModel origin, SKILL_TARGET_TYPE targetType, bool canDuel) { }
    public BattleActionModel(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public void SetTargetDetailType(BattleUnitModel model, bool isReuseAction) { }
    public void InitCoins() { }
    public void InitCoinResults() { }
    public void InitStaticData() { }
    public bool IsActivatedSupportiveProtectByThisAction() { return default; }
    public void CheckActivationOfSupportiveProtect() { }
    public bool IsSupportiveDefense() { return default; }
    public void RemoveTargetData(bool returnPrevTarget) { }
    public List<SinActionModel> GetOriginTargetSinActionsData(bool isOverlap) { return default; }
    public BattleUnitModel GetOriginMainTarget() { return default; }
    public bool HasOriginTarget() { return default; }
    public bool HasMainTarget() { return default; }
    public bool HasSubTarget() { return default; }
    public SinActionModel GetMainTargetSinAction() { return default; }
    public List<SinActionModel> GetSubTargetSinActionList() { return default; }
    public List<SinActionModel> GetTargetSinActionList() { return default; }
    public BattleUnitModel GetMainTarget() { return default; }
    public List<BattleUnitModel> GetTargetUnitModelList() { return default; }
    public List<BattleUnitModel> GetAliveTargetUnitModelList() { return default; }
    public void SetOriginTargetSinActions(List<SinActionModel> originTargetSinActions) { }
    public void ReadyOriginTargeting() { }
    public void AddTarget(SinActionModel targetSinAction) { }
    public void SetTargetAfterBattleStart(bool canDuel, bool attackEenemyOnly, SKILL_TARGET_TYPE overwritedTargetType) { }
    public void RedirectTarget(bool mainTargetAlive) { }
    public void SetTargetAuto(bool canDuel, bool attackEenemyOnly, SKILL_TARGET_TYPE overwritedTargetType) { }
    public void SetTargetBySortedTargetableSinActionList(bool canDuel, bool attackEnemyOnly, SKILL_TARGET_TYPE targetType) { }
    public void SetTargetAfterBattleStart_CutIn(bool canDuel, bool attackEenemyOnly, SKILL_TARGET_TYPE overwritedTargetType) { }
    public void SetTargetAuto_CutIn(bool canDuel, bool attackEenemyOnly, SKILL_TARGET_TYPE overwritedTargetType) { }
    public void SetTargetBySortedTargetableSinActionList_CutIn(bool canDuel, bool attackEnemyOnly, SKILL_TARGET_TYPE targetType) { }
    public void RemoveOneTargetSet(BattleActionModel otherAction) { }
    public bool CanDuelWithSameFaction() { return default; }
    public void SetTarget(List<SinActionModel> sortedTargetSinActions, bool canDuel) { }
    public void RecheckTargetList() { }
    public void AfterRecheckTargetList(bool valid, bool mainTargetAlive) { }
    public void ChangeAllTargetOnCompleteCommand(bool attackEnemyOnly, SKILL_TARGET_TYPE overwritedTargetType = default) { }
    public void ChangeMainTargetSinAction(SinActionModel changeTargetSinAction, BattleActionModel oppositeAction, bool forcely = false) { }
    public bool HasBeenChangedCurrentTargetBy(BattleActionModel oppositeAction) { return default; }
    public void ChangeAllSubTarget() { }
    public void RecheckSubTargetWhenChangeTargetNum(Il2CppSystem.Nullable<bool> overwriteAttackEnemyOnly = null, SKILL_TARGET_TYPE overwriteTargetType = default) { }
    public void RemoveAllTargetExceptMainTarget() { }
    public void RemoveUntargetableTarget() { }
    public int GetCurrentOccupiedWeight() { return default; }
    public int GetCurrentOccupiedWeight(SinActionModel targetSinAction) { return default; }
    public void AddPrimeTargets(bool canDuel) { }
    public bool GetPrimeTargetSinActions(out List<TargetSinActionData> primeTargetSinActions, out int remainedSlotNum) { primeTargetSinActions = default; remainedSlotNum = default; return default; }
    public List<SinActionModel> GetSatisfiedPrimeTargetSinActions() { return default; }
    public List<SinActionModel> ExtractSortedPrimeTargetSinActionList(List<PrimeTargetData> primeTargetDatas) { return default; }
    public List<SinActionModel> GetCollapsedTargetableSinActionList(List<SinActionModel> addedTargetSinActions = null, Il2CppSystem.Nullable<bool> attackEnemyOnly = null, SKILL_TARGET_TYPE targetType = default, bool canAttackAllyAssist = false) { return default; }
    public void SortSinActionList(List<SinActionModel> list, SKILL_TARGET_TYPE targetType) { }
    public List<BattleUnitModel> GetTargetableUnitList(bool canAttackAllyAssist = false) { return default; }
    public void SortTargetSlots(List<SinActionModel> targetSinActions, SKILL_TARGET_TYPE targetType) { }
    public float GetExpectedEgoErodeRate(BattleEgoModel egoModel) { return default; }
    public bool IsConsumeBuffSkill(BUFF_UNIQUE_KEYWORD buff) { return default; }
    public bool IsConsumeBullet() { return default; }
    public bool IsUseBuff(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsUseBuffStack(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsUseBuffTurn(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsAddBloodDinner() { return default; }
    public PairWithTargetUnitSinSet GetExpectedAllCalculationOnlyAbnormalityBattle() { return default; }
    public void MakeReusable() { }
    public void ResetAllTargetData() { }
    public void ResetCoinState() { }
    public void ResetDataWIthOutTargetData() { }
    public void AddAttackedTarget(BattleUnitModel target) { }
    public List<BattleUnitModel> GetAttackedTargetList() { return default; }
    public void CheckCoinDestroy(BattleActionModel winnerAction) { }
    public CoinModel GetHighestCoin() { return default; }
    public CoinModel GetDestroyTargetCoin() { return default; }
    public int GetSkillID() { return default; }
    public SKILL_TARGET_TYPE GetSkillTargetType() { return default; }
    public int GetAttackWeight() { return default; }
    public int GetOriginAttackWeight() { return default; }
    public DEFENSE_TYPE GetDefenseType() { return default; }
    public ATK_BEHAVIOUR GetSkillAtkType() { return default; }
    public bool TryGetOverwriteAtkBehaviour(CoinModel coin, out ATK_BEHAVIOUR atkBehaviour) { atkBehaviour = default; return default; }
    public bool IsSkillAtkType(ATK_BEHAVIOUR type) { return default; }
    public ATTRIBUTE_TYPE GetSkillAttributeType() { return default; }
    public bool IsSkillAttributeType(ATTRIBUTE_TYPE type) { return default; }
    public bool IsAttack() { return default; }
    public bool IsDefense() { return default; }
    public bool IsDefenseNotCounter() { return default; }
    public bool IsGuard() { return default; }
    public bool IsCounter() { return default; }
    public bool IsCanDuelDefense() { return default; }
    public bool IsEvade() { return default; }
    public bool IgnoreDefenseSkill(BattleUnitModel target) { return default; }
    public bool IgnoreSupportiveDefense(BattleUnitModel originTarget, BattleUnitModel supportiveDefender) { return default; }
    public bool IsActionable() { return default; }
    public void OnAttackCanceledByAbility(BATTLE_EVENT_TIMING timing) { }
    public bool CanBeChangedTarget() { return default; }
    public bool CanChangeMainTargetRegardlessSpeed(BattleActionModel otherAction) { return default; }
    public bool CanBeChangedTargetIgnoreSpeed(BattleActionModel otherAction) { return default; }
    public void ChangeEgoSkill(bool isOverClock) { }
    public bool TryChangeSkill(int skillID) { return default; }
    public bool ChangeSkill(SkillModel skill, bool saveOriginSkill = true) { return default; }
    public void ReturnPreviousSkill() { }
    public int GetResonanceIndexOrStack() { return default; }
    public int GetExpectedResonanceIndexOrStack() { return default; }
    public int GetExpectedResonanceIndexOrStack(List<int> indexes) { return default; }
    public int GetAttributeResonanceIndex() { return default; }
    public int GetPerfectResonanceStack() { return default; }
    public void CheckResonancePassive() { }
    public void OnAttributeResonance() { }
    public bool HasCommander(out int commander) { commander = default; return default; }
    public void SetDefenseLevel_After_UseSkill() { }
    public void ModifySpeedByParrying(int speed) { }
    public void ResetSpeedByParrying() { }
    public int RollSkillPower(CoinModel coin, OneCoinLog oneCoinLog, int idx, COIN_ROLL_TYPE rollType, BattleActionModel attackerActionOrNull, Il2CppSystem.Nullable<bool> isWinDuel = null, bool calculateSystemAdder = true) { return default; }
    public ParryingData RollSkillPowerParrying(BattleActionModel oppoAction, BattleLog_Parrying parryingLog, ParryingStatus parryingStatus) { return default; }
    public SkillPowerData CreateSkillPowerData(bool isValid, BATTLE_EVENT_TIMING timing, COIN_ROLL_TYPE rollType, BattleActionModel attackerActionOrNull = null, CoinModel coinOrNull = null) { return default; }
    public ParryingData CreateParryingData(bool isValid = true) { return default; }
    public bool CanRollAllCoinForUI(out List<BUFF_UNIQUE_KEYWORD> lackOfBuffs) { lackOfBuffs = default; return default; }
    public bool IsRetreatSkill() { return default; }
    public bool IsCommandRetreatSkill() { return default; }
    public bool CanRollCoin(CoinModel coin, out List<BUFF_UNIQUE_KEYWORD> lackOfBuffs, out bool forceToEndSkill) { lackOfBuffs = default; forceToEndSkill = default; return default; }
    public void Behave(BattleRunLog runLog, BattleLog actionLog, BattleActionModel attackerActionOrNull = null, bool isLoserAttackExpected = false, BattleActionModel loserActionOrNull = null) { }
    public bool BeforeCompleteCommand(BATTLE_EVENT_TIMING timing, out int newSkillID) { newSkillID = default; return default; }
    public void OnChangeSkillBeforeCompleteCommand(BATTLE_EVENT_TIMING timing) { }
    public void ActivateGuard(BattleRunLog runLog, BattleLog_Guard actionLog, BattleActionModel attackerActionOrNull) { }
    public void CheckOneOnOneDuelState() { }
    public bool IsOneOnOneDuel(BattleActionModel opponentAction) { return default; }
    public void OnCompleteCommand(BATTLE_EVENT_TIMING timing) { }
    public void OnBattleStart(BATTLE_EVENT_TIMING timing) { }
    public bool CanAttackTargets() { return default; }
    public bool CheckTargetableTarget() { return default; }
    public void OnEndBehave_Refresh() { }
    public void AffectToReturnUnit(List<OnReleaseStandByOrOnReturnData> list) { }
    public void CallTargetDefenseActionsByAttack(BattleRunLog runLog, DEFENSE_TYPE type, bool isDuelExpected, bool canDuel, BATTLE_EVENT_TIMING timing, OneCoinLog_Attack oneCoinLog = null, BattleUnitModel specificTarget = null, bool mainTargetExclusive = false) { }
    public void OnRoundStart_After() { }
    public void OnBeforeTurn(BATTLE_EVENT_TIMING timing) { }
    public void OnCancelAction() { }
    public void OnBeforeDefense() { }
    public void OnStartTurn_BeforeLog(BATTLE_EVENT_TIMING timing, bool isDuelExpected) { }
    public void OnStartTurn_AfterLog(BATTLE_EVENT_TIMING timing) { }
    public void OnTryEvade(BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnStartDuel(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
    public void OnBeforeParryingOnce(BattleActionModel oppoAction) { }
    public void OnBeforeParryingOnce_AfterLog(BattleActionModel oppoAction) { }
    public void OnDuelAfter_BeforeLog(PARRYING_RESULT result, BattleActionModel oppoAction, int parryingCount, int selfRemainedCoin, int oppoRemainedCoin, BATTLE_EVENT_TIMING timing) { }
    public void OnDuelAfter_AfterLog(PARRYING_RESULT result, BattleActionModel oppoAction, int selfRemainedCoin, int oppoRemainedCoin, BATTLE_EVENT_TIMING timing) { }
    public void OnAfterParryingOnce_BeforeLog(BattleActionModel opponentAction, PARRYING_RESULT reuslt, BATTLE_EVENT_TIMING timing) { }
    public void OnAfterParryingOnce_AfterLog(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing, BattleLog_Parrying lastLogOrNull) { }
    public void OnWinParrying(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
    public void OnLoseParrying(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
    public void OnWinDuel(BattleActionModel opponentAction, int parryingCount, int remainedOwenrCoin, int remainedOpponentCoin, BATTLE_EVENT_TIMING timing, BattleLog_Parrying lastLogOrNull) { }
    public void CheckExtractAbility(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
    public void FirstBsGaugeUpWithDuelableGuard(BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing, BattleLog_Parrying lastLog) { }
    public void OnLoseDuel(BattleActionModel opponentAction, int parryingCount, int remainedOwenrCoin, int remainedOpponentCoin, BATTLE_EVENT_TIMING timing) { }
    public void BeforeBehaviour(BATTLE_EVENT_TIMING timing) { }
    public void OnStartBehaviour(BATTLE_EVENT_TIMING timing) { }
    public void OnCriticalIsActivated(CoinModel coin, BATTLE_EVENT_TIMING timing, Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { }
    public void OnAttackConfirmed(CoinModel coin, BattleUnitModel target, BATTLE_EVENT_TIMING timing, bool isCritical) { }
    public void BeforeGiveAttackDamage(CoinModel coin, BattleUnitModel target, Il2CppSystem.Nullable<bool> isWinDuel, bool isCritical, BATTLE_EVENT_TIMING timing) { }
    public void OnSucceedAttack(CoinModel coin, BattleUnitModel target, int finalDmg, int realDmg, int realHpDmg, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public bool CanGiveConcentratedAttack() { return default; }
    public void OnSucceedEvade(BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnFailedEvade(BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnStartCoin(CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public void OnEndCoin_BeforeLog(CoinModel coin, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public void OnEndCoin_AfterLog(CoinModel coin, bool isCritical, BATTLE_EVENT_TIMING timing) { }
    public void OnEndAttack(int accumulatedDmg, int accumulatedHpDmg, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing, BattleLog_Duel duelLogOrNull) { }
    public void OnEndBehaviour(BattleRunLog runLog, BATTLE_EVENT_TIMING timing, bool isLoserAttackExpected) { }
    public void OnGiveBsGaugeUp(CoinModel coinOrNull, BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, bool onExplosion) { }
    public void OnEndTurn(BATTLE_EVENT_TIMING timing) { }
    public void OnDiscarded(BATTLE_EVENT_TIMING timing) { }
    public void OnKillTarget(BattleUnitModel target, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public void OnBreakTarget(BattleUnitModel target, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public void OnDestroyTargetPart(BattleUnitModel_Abnormality_Part target, CoinModel coinOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public void Done() { }
    public void DoneWithAction() { }
    public void AddSinStock() { }
    public int GetExpectedMinCoinValue(SinActionModel oppoSinActionOrNull, out int adder) { adder = default; return default; }
    public int GetExpectedMaxCoinValue(SinActionModel oppoSinActionOrNull, out int adder) { adder = default; return default; }
    public int GetExpectedMinCoinValue(UnitSinModel oppoSin, out int adder) { adder = default; return default; }
    public int GetExpectedMaxCoinValue(UnitSinModel oppoSin, out int adder) { adder = default; return default; }
    public int GetExpectedCalculation(SinActionModel oppoSinActionOrNull, BattleActionModel oppoActionOrNull, bool isMin, out int adder) { adder = default; return default; }
    public int GetExpectedRateOfIncreaseAndDecreaseDamage() { return default; }
    public int GetExpectedRateOfIncreaseAndDecreaseDamageByTarget(SinActionModel targetSinActionOrNull = null, BattleActionModel targetActionOrNull = null) { return default; }
    public int GetExpectedDamage(CalculationType type, List<int> indexes = null, SinActionModel targetSinActionOrNull = null, BattleActionModel oppoActionOrNull = null) { return default; }
    public int GetExpectedDamageByTarget(CalculationType type, SinActionModel targetSinAction, BattleActionModel targetActionOrNull, List<int> indexes = null) { return default; }
    public bool IsDuelExpcted(BattleActionModel oppoAction) { return default; }
    public int GetParryingCalculation(SinActionModel oppoSinActionOrNull, BattleActionModel oppoActionOrNull, bool isMin, out int adder) { adder = default; return default; }
    public int GetDamageCalculation(SinActionModel targetSinActionOrNull, BattleActionModel targetActionModelOrNull, bool isMin, out int adder) { adder = default; return default; }
    public int GetSnowBallingCalculation(SinActionModel oppoSinActionOrNull, BattleActionModel oppoActionOrNull, bool isMin, bool isOpponentEvade, out int adder) { adder = default; return default; }
    public int GetDefaultAllCoinCalculation(bool isMin, bool isParrying, bool isOpponentEvade) { return default; }
    public int GetParryingAdder(BattleActionModel oppoActionOrNull) { return default; }
    public int GetMinExpectedDamage(SinActionModel targetSinAction, List<int> selectedIndexes) { return default; }
    public float GetCriticalChance(CoinModel coin, out Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { affectKeywords = default; return default; }
    public bool CanTeamKill() { return default; }
    public int GetSkillLevel(int resonanceIndex, out int allCorrectionValue, out int effectCorrectionValue) { allCorrectionValue = default; effectCorrectionValue = default; return default; }
    public int GetSkillPower(COIN_ROLL_TYPE rollType, BATTLE_EVENT_TIMING timing, List<CoinModel> coinList = null, BattleActionModel attackerActionOrNull = null) { return default; }
    public int GetExpectedSkillPower(COIN_ROLL_TYPE rollType, SinActionModel expectedTargetSinActionOrNull = null, BattleActionModel attackerActionOrNull = null) { return default; }
    public int GetExpectedSkillPower(COIN_ROLL_TYPE rollType, List<int> indexes, SinActionModel expectedTargetSinActionOrNull = null) { return default; }
    public int GetCoinScale(CoinModel coin, bool includeAdder = true, BattleActionModel oppoActionOrNull = null, BattleActionModel attackerActionOrNull = null) { return default; }
    public Il2CppSystem.Nullable<int> OverrideCoinScale(CoinModel coin, int originScaleAdder) { return default; }
    public int GetExpectedCoinScale(CoinModel coin, COIN_ROLL_TYPE rollType, bool includeAdder = true, BattleActionModel oppoActionOrNull = null, SinActionModel targetSinActionOrNull = null) { return default; }
    public int GetAttackHpDmgAdder(CoinModel coin, bool isWinDuel, BattleUnitModel target = null) { return default; }
    public int GetExpectedAttackHpDmgAdder(CoinModel coin, bool isWinDuel, BattleUnitModel target = null) { return default; }
    public int GetCoinScaleAdder(CoinModel coin, BattleActionModel oppoActionOrNull, BattleActionModel attackerActionOrNull = null) { return default; }
    public int GetExpectedCoinScaleAdder(CoinModel coin, COIN_ROLL_TYPE rollType, BattleActionModel oppoActionOrNull = null, SinActionModel targetSinActionOrNull = null) { return default; }
    public int GetSkillPowerResultAdder(BATTLE_EVENT_TIMING timing, BattleActionModel attackerActionOrNull = null, bool calculateSystemAdder = true, CoinModel coinOrNull = null) { return default; }
    public int GetExpectedSkillPowerAdder(COIN_ROLL_TYPE rollType, SinActionModel expectedTargetSinActionOrNull = null) { return default; }
    public int GetExpectedSkillPowerResultAdder(List<int> indexes = null, SinActionModel opppoSinActionOrNull = null, BattleActionModel oppoActionOrNull = null) { return default; }
    public float GetAttackDmgMultiplier(CoinModel coin, BattleUnitModel target, bool isWinDuel, bool isCritical, bool isOneSideAttack, OneCoinLog_Attack forEditorItCanBeNull = null) { return default; }
    public float GetExpectedAttackDmgMultiplier(CoinModel coin, BattleUnitModel targetOrNull = null, SinActionModel targetSinActionOrNull = null) { return default; }
    public int GetAttackDmgAdder(CoinModel coin, BattleUnitModel target, bool isWinDuel) { return default; }
    public int GetExpectedAttackDmgAdder(CoinModel coin, BattleUnitModel targetOrNull = null) { return default; }
    public int GetOppoSkillPowerResultAdderOnTakeAtkDmg() { return default; }
    public static bool BothCanDuelAndAttackSkill(BattleActionModel a, BattleActionModel b) { return default; }
    public static bool BothCanDuelAndAtLeastOneAttackSkill(BattleActionModel a, BattleActionModel b) { return default; }
    public static bool CanDuelBoth(BattleActionModel a, BattleActionModel b) { return default; }
    public bool CanDuel(BattleActionModel opponentAction) { return default; }
    public bool CanDuelWithoutCheckNull(BattleActionModel opponentAction) { return default; }
    public bool IsPanicBlock() { return default; }
    public List<Il2CppSystem.Object> GetDescArgs(BattleActionModel action, BattleUnitModel target) { return default; }
    public List<Il2CppSystem.Object> GetDescArgs(BattleActionModel action) { return default; }
    public bool IsAllCoinHead() { return default; }
    public bool IsAllCoinHit() { return default; }
    public int GetHeadCoinNum() { return default; }
    public int GetTailCoinNum() { return default; }
    public int GetUsableInDuelCoinNum() { return default; }
    public bool IsFirstCoin(CoinModel coin) { return default; }
    public bool IsLastCoin(CoinModel coin) { return default; }
    public bool CheckPersonalitySkillSpecificType(SKILL_KEYWORD keyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool CheckSkillGivingBuffCategory(BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public bool CheckSkillGivingBuff(BUFF_UNIQUE_KEYWORD buffKeyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public bool IsGainBullet() { return default; }
    public CoinModel GetCoin(int i) { return default; }
    public CoinModel GetFirstCoin() { return default; }
    public CoinModel GetLastCoin() { return default; }
    public int GetMpUsage() { return default; }
    public bool IsMultiTarget() { return default; }
    public bool IsReusedAction() { return default; }
    public void BeforeAttack(BATTLE_EVENT_TIMING timing) { }
    public int GetFinalSkillPowerResult(BATTLE_EVENT_TIMING timing) { return default; }
    public int GetParryingResultAdder(int actorResult, BattleActionModel oppoAction, int oppoResult, int parryingCount) { return default; }
    public int GetExpectedParryingResultAdder(int actorResult, BattleActionModel oppoActionOrNull, int oppoResult) { return default; }
    public int GetOpponentParryingResultAdder(int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public int GetExpectedOpponentParryingResultAdder(int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public void OverWriteSkill(int defaultValue, int coinNum, int coinScale, OPERATOR_TYPE operatorType) { }
    public bool IsRandomTarget() { return default; }
    public bool IsTargetableSlot(SinActionModel attackerSinAction) { return default; }
    public bool IsSkillAbsorbingThisDamage() { return default; }
    public bool IsDefenseSkillForOther(BattleUnitModel originTarget, BattleActionModel opponentActionOrNull = null) { return default; }
    public bool AttackByMpDmgRatherThanHpDmg(CoinModel coin, int resultDmg, BattleUnitModel target) { return default; }
    public bool BlockLoseBuffByReactWithAction(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical = null) { return default; }
    public int ChangeAttackDamage(CoinModel coin, BattleUnitModel target, int resultDmg, ref bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { return default; }
    public void OnSkillChangedEgo(bool isOverClock, BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd_After() { }
    public void OnAddCoinByAbility(CoinModel newCoin, BATTLE_EVENT_TIMING timing) { }
    public float GetGiveBsGaugeUpMultiplier(bool onGiveExplosion, BattleUnitModel target, CoinModel coinOrNull) { return default; }
    public int GetGiveBsGaugeUpAdder(bool onGiveExplosion, BattleUnitModel target, CoinModel coinOrNull) { return default; }
    public bool HasCoinOperatorType(OPERATOR_TYPE type) { return default; }
    public bool HasSuperCoin() { return default; }
    public void StackNextTurnAggroAdder() { }
    public void OnUseStageBuffBySkill(BUFF_UNIQUE_KEYWORD keyword, int stack) { }
    public int GetUsedStageBuffStack(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public void OnUseBuffBySkill(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn) { }
    public bool UsedBuffStack(BUFF_UNIQUE_KEYWORD keyword, int stack = 1) { return default; }
    public bool UsedBuffTurn(BUFF_UNIQUE_KEYWORD keyword, int turn = 1) { return default; }
    public int GetUsedBuffStack(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public int GetUsedBuffTurn(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool OverwriteCriticalResult(CoinModel coin, bool tempCritical, out Il2CppSystem.Nullable<bool> overwriteCriticalResult) { overwriteCriticalResult = default; return default; }
    public bool CanDealTarget(BattleUnitModel target, CoinModel coin) { return default; }
    public bool BlockGivingBuff(BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<int> activeRound, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public bool ExpectedBlockGivingBuff(BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public void RightBeforeGiveBuffBySkill(BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
    public void RightAfterGiveBuffBySkill(BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int resultStack, int resultTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical, CoinModel coinOrNull) { }
    public bool IsReusable() { return default; }
    public bool IsChangeable() { return default; }
    public void OnOrderCutInAction(BattleActionModel newAction) { }
    public void AddTemporarySkillAbilityToSkill(SkillAbility tempSkillAbility, string scriptName = null, float jsonValue = 0f, int idx = -1, int turnLimit = 99, BuffReferenceData info = null) { }
    public void RemoveAllSpecificSkillAbility(Il2CppSystem.Type targetSkillAbility) { }
    public void AddCoinIgnoredTiming(BATTLE_EVENT_TIMING timing) { }
    public bool IsBlockingTargetBurstBuffEffectReact(BattleUnitModel target, int stack, int turn, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public bool IsBlockingTargetSinkingBuffEffectReact(BattleUnitModel target, int stack, int turn, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public bool OverwriteParryingResult(int tempActorResult, BattleActionModel oppoAction, int tempOppoResult, out Il2CppSystem.Nullable<int> overwriteResult) { overwriteResult = default; return default; }
    public bool TryGetForcedCoinResult(Il2CppSystem.Nullable<bool> isParrying, out COIN_RESULT result, BattleActionModel oppoActionOrNull = null) { result = default; return default; }
    public COIN_RESULT GetForcedCoinResult(Il2CppSystem.Nullable<bool> isParrying) { return default; }
    public BattleActionSystemAbility AddAbilityThisRound(BATTLE_ACTION_SYSTEM_KEYWORD keyword, int stack, int turn = 1) { return default; }
    public BattleActionSystemAbility AddAbilityNextRound(BATTLE_ACTION_SYSTEM_KEYWORD keyword, int stack, int turn = 1) { return default; }
    public bool HasSystemAbility(BATTLE_ACTION_SYSTEM_KEYWORD keyword) { return default; }
    public BattleActionSystemAbility GetSystemAbility(BATTLE_ACTION_SYSTEM_KEYWORD keyword) { return default; }
    public void DestroySystemAbility(BATTLE_ACTION_SYSTEM_KEYWORD keyword) { }
    public void MarkAsExtracted() { }
    public void OnAddBattleAction(SinActionModel targetSinActionNullable) { }
    public void OnRemoveBattleAction() { }
    public void OnSetExpectedTarget(BattleActionModel targetAction) { }
    public bool IsRunUniqueAction(UniqueCutInTiming uniqueTiming, BattleActionModel mainAction, BattleActionModel oppoActionNullable) { return default; }
    public bool _GetAliveTargetUnitModelList_b__83_0(BattleUnitModel unit) { return default; }
    public bool _CheckTargetableTarget_b__190_0(BattleUnitModel x) { return default; }
}

public class BattleUnitBuffManager : Singleton<BattleUnitBuffManager>
{
    [StructLayout(LayoutKind.Explicit)]
    public struct UseBuffData
    {
        // Native Field Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr__keyword;
        private static readonly System.IntPtr NativeFieldInfoPtr__stack;
        private static readonly System.IntPtr NativeFieldInfoPtr__turn;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_GetKeyword_Public_BUFF_UNIQUE_KEYWORD_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_GetUsedStack_Public_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_GetUsedTurn_Public_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_UsedStack_Public_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_UsedTurn_Public_Boolean_Int32_0;

        // Fields
        [FieldOffset(0)]
        public BUFF_UNIQUE_KEYWORD _keyword;

        [FieldOffset(4)]
        public int _stack;

        [FieldOffset(8)]
        public int _turn;

        // Constructors
        public UseBuffData(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn) { }

        // Methods
        public BUFF_UNIQUE_KEYWORD GetKeyword() { return default; }
        public int GetUsedStack() { return default; }
        public int GetUsedTurn() { return default; }
        public bool UsedStack(int stack) { return default; }
        public bool UsedTurn(int turn) { return default; }
        public Il2CppSystem.Object BoxIl2CppObject() { return default; }
    }

    // Native Field Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr__buffDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__buffPositiveTypeDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__sinBuffDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__panicBuffDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__buffCategoryDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__buffKeywordDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__usedBuffStackAndTurnDic;
    private static readonly System.IntPtr NativeFieldInfoPtr__buffEffectDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__ignoreCheckBreakKeywordList;
    private static readonly System.IntPtr NativeFieldInfoPtr__defaultPanicTypeList;
    private static readonly System.IntPtr NativeFieldInfoPtr__stageBuffManager;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_StageBuffManager_Public_Static_get_StageBuffManager_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Clear_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetType_Public_Type_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPositiveType_Public_BUF_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsPositiveBuff_Public_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsNegativeBuff_Public_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsPanicBuff_Public_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsSinBuff_Public_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasCategory_Public_Boolean_BUFF_UNIQUE_KEYWORD_BUFF_CATEGORY_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasKeyword_Public_Boolean_BUFF_UNIQUE_KEYWORD_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckNewKeyword_Private_Void_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateBuff_Public_BuffModel_List_1_BuffModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAllKeywordsWithCategory_Public_List_1_BUFF_UNIQUE_KEYWORD_BUFF_CATEGORY_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAllKeywordsWithCategoryExceptKeyword_Public_List_1_BUFF_UNIQUE_KEYWORD_BUFF_CATEGORY_KEYWORD_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsIgnoreCheckBreeak_Public_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBuff_Public_Void_Int32_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUsedBuffStack_Public_Int32_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUsedBuffTurn_Public_Int32_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryGetBuffEffect_Public_Boolean_BUFF_UNIQUE_KEYWORD_byref_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryAddBuffEffect_Public_Void_BUFF_UNIQUE_KEYWORD_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsDefaultPanic_Public_Static_Boolean_PANIC_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Properties
    public Dictionary<BUFF_UNIQUE_KEYWORD, Il2CppSystem.Type> _buffDictionary { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, BUF_TYPE> _buffPositiveTypeDictionary { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, bool> _sinBuffDictionary { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, bool> _panicBuffDictionary { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, List<BUFF_CATEGORY_KEYWORD>> _buffCategoryDictionary { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, List<BUFF_UNIQUE_KEYWORD>> _buffKeywordDictionary { get; set; }
    public Dictionary<int, List<UseBuffData>> _usedBuffStackAndTurnDic { get; set; }
    public Dictionary<BUFF_UNIQUE_KEYWORD, string> _buffEffectDictionary { get; set; }
    public List<BUFF_UNIQUE_KEYWORD> _ignoreCheckBreakKeywordList { get; set; }
    public static List<PANIC_TYPE> _defaultPanicTypeList { get; set; }
    public StageBuffManager _stageBuffManager { get; set; }
    public static StageBuffManager StageBuffManager { get; }

    // Constructors
    public BattleUnitBuffManager() { }
    public BattleUnitBuffManager(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public virtual void RandomizeCryptoKey() { }
    public void Clear(bool releaseSingleton = true) { }
    public Il2CppSystem.Type GetType(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public BUF_TYPE GetPositiveType(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool IsPositiveBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool IsNegativeBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool IsPanicBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool IsSinBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool HasCategory(BUFF_UNIQUE_KEYWORD keyword, BUFF_CATEGORY_KEYWORD category) { return default; }
    public bool HasKeyword(BUFF_UNIQUE_KEYWORD keyword, BUFF_UNIQUE_KEYWORD conditionKeyword) { return default; }
    public void CheckNewKeyword(BUFF_UNIQUE_KEYWORD keyword) { }
    public BuffModel CreateBuff(List<BuffModel> listToAdd, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public List<BUFF_UNIQUE_KEYWORD> GetAllKeywordsWithCategory(BUFF_CATEGORY_KEYWORD category) { return default; }
    public List<BUFF_UNIQUE_KEYWORD> GetAllKeywordsWithCategoryExceptKeyword(BUFF_CATEGORY_KEYWORD category, BUFF_UNIQUE_KEYWORD exceptKeyword) { return default; }
    public void Init() { }
    public bool IsIgnoreCheckBreeak(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public void OnUseBuff(int InstanceID, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public int GetUsedBuffStack(int instanceID, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public int GetUsedBuffTurn(int instanceID, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public bool TryGetBuffEffect(BUFF_UNIQUE_KEYWORD keyword, out string effectLabel) { effectLabel = default; return default; }
    public void TryAddBuffEffect(BUFF_UNIQUE_KEYWORD keyword, string effectLabel) { }
    public static bool IsDefaultPanic(PANIC_TYPE panicType) { return default; }
}

public class SkillModel : Il2CppSystem.Object
{
    // Nested Classes
    [System.Serializable]
    public sealed class __c : Il2CppSystem.Object
    {
        public static __c __9 { get; set; }
        public static Il2CppSystem.Action<CoinModel> __9__221_0 { get; set; }
        public static Il2CppSystem.Action<CoinModel> __9__222_0 { get; set; }
        public static Il2CppSystem.Action<CoinModel> __9__223_0 { get; set; }
        public static Il2CppSystem.Predicate<CoinModel> __9__225_0 { get; set; }
        public static Il2CppSystem.Predicate<CoinModel> __9__226_0 { get; set; }
        public static Il2CppSystem.Predicate<CoinModel> __9__227_0 { get; set; }
        public static Il2CppSystem.Predicate<CoinModel> __9__239_0 { get; set; }

        public __c() : base(default(System.IntPtr)) { }
        public __c(System.IntPtr pointer) : base(pointer) { }

        public void _InitCoins_b__221_0(CoinModel x) { }
        public void _InitCoinResults_b__222_0(CoinModel x) { }
        public void _InitStaticData_b__223_0(CoinModel x) { }
        public bool _GetHeadCoinNum_b__225_0(CoinModel x) { return default; }
        public bool _GetTailCoinNum_b__226_0(CoinModel x) { return default; }
        public bool _GetHitCoinNum_b__227_0(CoinModel x) { return default; }
        public bool _RemoveAllTempCoins_b__239_0(CoinModel x) { return default; }
    }

    public sealed class __c__DisplayClass115_0 : Il2CppSystem.Object
    {
        public SKILL_KEYWORD keyword { get; set; }

        public __c__DisplayClass115_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass115_0(System.IntPtr pointer) : base(pointer) { }

        public bool _HasKeyword_b__0(SkillAbility x) { return default; }
        public bool _HasKeyword_b__1(CoinModel x) { return default; }
    }

    public sealed class __c__DisplayClass268_0 : Il2CppSystem.Object
    {
        public Il2CppSystem.Type targetSkillAbility { get; set; }

        public __c__DisplayClass268_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass268_0(System.IntPtr pointer) : base(pointer) { }

        public bool _RemoveAllSpecificSkillAbility_b__0(SkillAbility x) { return default; }
    }

    public sealed class __c__DisplayClass40_0 : Il2CppSystem.ValueType
    {
        public HashSet<string> candidates { get; set; }

        public __c__DisplayClass40_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass40_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass46_0 : Il2CppSystem.Object
    {
        public PossibleCaculatingData data { get; set; }

        public __c__DisplayClass46_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass46_0(System.IntPtr pointer) : base(pointer) { }

        public bool _CalculateAllPossibleDatas_b__0(PossibleResultData x) { return default; }
    }

    public sealed class __c__DisplayClass55_0 : Il2CppSystem.Object
    {
        public List<AbilityBase> result { get; set; }

        public __c__DisplayClass55_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass55_0(System.IntPtr pointer) : base(pointer) { }

        public void _GetAbilityList_b__0(CoinModel x) { }
    }

    // Fields
    public SkillDataModel _skillData;
    public List<SkillAbility> _skillAbilityList;
    public bool _coinListCacheDirty;
    public int _FirstValidCoinIndex_k__BackingField;
    public List<CoinModel> _validCoinListCache;
    public List<CoinModel> _coinList;
    public List<ICoinAdderSkillAbility> _AdderAbilityList_k__BackingField;
    public List<PossibleResultData> _possibleResultDataList;
    public CoinStatistics _CoinStatistics_k__BackingField;
    public static string _DEFAULT;
    public static string _EMPTY;
    public static string _SKILL_ICON;
    public bool _isCopiedSkill;
    public Il2CppSystem.Nullable<bool> overrideCanDuel;
    public SKILL_TARGET_TYPE overrideTargetType;
    public List<SKILL_KEYWORD> _skillKeywords;
    public static Dictionary<string, Il2CppSystem.Type> _typeCache;
    public List<SkillAbility> _tempSkillAbilityList;

    // Properties
    public SkillDataModel skillData { get { return default; } }
    public List<SkillAbility> SkillAbilityList { get { return default; } }
    public int FirstValidCoinIndex { get { return default; } set { } }
    public List<CoinModel> CoinList { get { return default; } }
    public List<ICoinAdderSkillAbility> AdderAbilityList { get { return default; } set { } }
    public List<CoinModel> StaticCoinList { get { return default; } }
    public CoinStatistics CoinStatistics { get { return default; } set { } }

    // Constructors
    public SkillModel(System.IntPtr pointer) : base(pointer) { }
    public SkillModel(SkillStaticData info, int level, int gaksungLevel) : base(default(System.IntPtr)) { }
    public SkillModel(SkillModel skill) : base(default(System.IntPtr)) { }
    public SkillModel(SkillModel skill, int defaultValue, int coinNum, int coinScale, OPERATOR_TYPE operatorType) : base(default(System.IntPtr)) { }

    // Methods
    public List<CoinModel> GetActiveCoinList(BattleActionModel action, BATTLE_EVENT_TIMING timing = default) { return default; }
    public void CreateSkillAbility(AbilityData ability, int index) { }
    public Il2CppSystem.Type ResolveAbilityType(string scriptName) { return default; }
    public IEnumerable<string> GetTypeNameCandidates(string scriptName) { return default; }
    public void Init() { }
    public void MakeCoinListCacheDirty() { }
    public void OnRoundStartInit() { }
    public bool IsSkillValid() { return default; }
    public List<CoinResult> CalculatePossiblePowerCases(BattleActionModel action, int skillPower, BattleActionModel oppoAction, float headProbAdder) { return default; }
    public void CalculateAllPossibleDatas(int skillPowerAdder = 0, BattleActionModel action = null) { }
    public void Init(SkillStaticData info, int level, int gaksungLevel) { }
    public void Init(SkillModel skill) { }
    public void Init(SkillModel skill, int defaultValue, int coinNum, int coinScale, OPERATOR_TYPE operatorType) { }
    public void InitStage(BattleUnitModel actor) { }
    public void ResetCoinState() { }
    public void ChangeLevel(int level) { }
    public List<BUFF_UNIQUE_KEYWORD> GetCosumeKeywordList() { return default; }
    public List<ConsumeBuffData> GetSkillConsume(bool isIncludeOptionalConsumes) { return default; }
    public List<AbilityBase> GetAbilityList() { return default; }
    public int GetID() { return default; }
    public virtual int GetSkillDataLevel() { return default; }
    public virtual int GetGaksungLevel() { return default; }
    public virtual int GetSkillTier() { return default; }
    public int GetInformationID() { return default; }
    public string GetSkillName() { return default; }
    public string GetSkillIconID() { return default; }
    public string OverwriteSkillName() { return default; }
    public string OverwriteSkillIconID() { return default; }
    public Sprite GetSkillSprite() { return default; }
    public bool IsShowSkillDefaultValue() { return default; }
    public bool IsShowCoinScale() { return default; }
    public bool IsAttack() { return default; }
    public bool IsAttackOrCounter() { return default; }
    public bool IsDefense() { return default; }
    public bool IsDefenseNotCounter() { return default; }
    public bool IsConsumeBuffSkill(BUFF_UNIQUE_KEYWORD buff) { return default; }
    public bool IsConsumeBullet() { return default; }
    public bool IsGainBullet(UnitModel unit) { return default; }
    public int GetConsumeBulletCount(BattleUnitModel owner) { return default; }
    public bool IsUseBuff(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsUseBuffStack(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsUseBuffTurn(BUFF_UNIQUE_KEYWORD buff, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool IsAddBloodDinner() { return default; }
    public virtual string GetSkillActionScript() { return default; }
    public virtual string GetSkillInfoRawText() { return default; }
    public string GetSkillInfoFlavorText() { return default; }
    public virtual List<AbilityData> GetSkillAbilityScript() { return default; }
    public virtual List<SkillActionData> GetSkillActionData() { return default; }
    public virtual ATTRIBUTE_TYPE GetAttributeType() { return default; }
    public ATTRIBUTE_TYPE OverwriteAttributeType() { return default; }
    public virtual ATK_BEHAVIOUR GetAttackType() { return default; }
    public virtual DEFENSE_TYPE GetDefenseType() { return default; }
    public bool IsEgoSkill() { return default; }
    public bool IsEgoOverclock() { return default; }
    public virtual SKILL_TYPE GetSkillEgoType() { return default; }
    public virtual MOTION_DETAIL GetSkillMotion() { return default; }
    public virtual VIEW_TYPE GetViewType() { return default; }
    public int GetCalculatedSkillLevel(int unitLevel = 0) { return default; }
    public int GetSkillLevelCorrection() { return default; }
    public virtual float GetSkillRange() { return default; }
    public virtual float GetSkillAreaRange() { return default; }
    public virtual int GetAttackWeight(BattleActionModel action) { return default; }
    public int GetOriginAttackWeight() { return default; }
    public virtual SKILL_TARGET_TYPE GetSkillTargetType() { return default; }
    public virtual bool CanTeamKill() { return default; }
    public virtual bool CanTeamKillOnStableOverclock(BattleActionModel action) { return default; }
    public bool CanDuel(BattleActionModel action, BattleActionModel opponentActionOrNull = null) { return default; }
    public virtual bool CanBeChangedTarget(BattleActionModel ownerAction) { return default; }
    public bool CanChangeMainTargetRegardlessSpeed(BattleActionModel otherAction) { return default; }
    public bool CanBeChangedTargetIgnoreSpeed(BattleActionModel action, BattleActionModel otherAction) { return default; }
    public int GetMpUsage() { return default; }
    public int GetCoinNum() { return default; }
    public OPERATOR_TYPE GetCoinOperatorType() { return default; }
    public int GetCoinScale() { return default; }
    public bool IsAreaSkill() { return default; }
    public List<SkillCoinData> GetCoinData() { return default; }
    public List<SKILL_KEYWORD> GetAdditionalSkillKeywords() { return default; }
    public bool HasAdditionalSkillKeyword(SKILL_KEYWORD keyword) { return default; }
    public bool HasKeyword(SKILL_KEYWORD keyword) { return default; }
    public List<SKILL_KEYWORD> GetAllKeywords(bool includeAdditional = true) { return default; }
    public List<Il2CppSystem.Object> GetDescArgs(BattleActionModel action, BattleUnitModel target) { return default; }
    public List<Il2CppSystem.Object> GetDescArgs(BattleActionModel action) { return default; }
    public bool IsShow() { return default; }
    public bool IgnoreDefenseSkill(BattleActionModel action, BattleUnitModel target) { return default; }
    public bool IgnoreSupportiveDefense(BattleActionModel action, BattleUnitModel originTarget, BattleUnitModel supportiveDefender) { return default; }
    public bool IsActionable(BattleActionModel action) { return default; }
    public bool IsActionableByCoin() { return default; }
    public bool IsPanicBlock() { return default; }
    public bool IsDefenseSkillForOther(BattleUnitModel self, BattleUnitModel originTarget, BattleActionModel opponentActionOrNull) { return default; }
    public bool IsSkillAbsorbingThisDamage() { return default; }
    public bool AttackByMpDmgRatherThanHpDmg(BattleActionModel action, CoinModel coin, int resultDmg, BattleUnitModel target) { return default; }
    public bool BlockLoseBuffByReactWithAction(BattleActionModel action, CoinModel coinOrNull, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public bool BlockGivingBuff(BattleActionModel action, BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public bool ExpectedBlockGivingBuff(BattleActionModel action, BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public bool CanUseSkill(BattleUnitModel actor) { return default; }
    public bool CanDealTarget(BattleActionModel action, BattleUnitModel target, CoinModel coin) { return default; }
    public bool CanCheckErode(BattleActionModel action) { return default; }
    public List<PrimeTargetData> GetPrimeTargets(BattleActionModel action) { return default; }
    public List<PossibleReturnData> GetAllPossibleResults(float coinProbAdder, int skillPowerAdder, BattleActionModel action = null, SinActionModel expectedTargetSinActionOrNull = null, BattleActionModel expectedTargetActionOrNull = null) { return default; }
    public float GetEventProb(float cut, float coinProbAdder, bool up, int adder = 0) { return default; }
    public int GetExpectedChoiceEventMaxResult(int adder = 0) { return default; }
    public int GetExpectedChoiceEventMinResult(int adder = 0) { return default; }
    public int GetCoinResultOnce(BattleActionModel action, BattleActionModel oppoActionOrNull, int idx, float coinProbAdder, CoinModel coin, ref SkillPowerData spData, OneCoinLog oneCoinLog, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isWinDuel, BattleActionModel attackerActionOrNull = null) { return default; }
    public OneCoinResult CreateOneCoinResult(BattleActionModel action, int idx, CoinModel coin, int result, bool isHead, BattleActionModel oppoActionOrNull = null, BattleActionModel attackerActionOrNull = null) { return default; }
    public int GetCoinResult(UnitModel unit, float coinProbAdder, ref AllCoinResult coinTotalResult) { return default; }
    public void OnBattleStart(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnSkillChangedEgo(BattleActionModel action, bool isOverClock, BATTLE_EVENT_TIMING timing) { }
    public void OnChangeSkillBeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnBeforeTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnCancelAction(BattleActionModel action) { }
    public void OnBeforeDefense(BattleActionModel action) { }
    public void OnStartTurn_BeforeLog(BattleActionModel action, List<BattleUnitModel> targets, BATTLE_EVENT_TIMING timing) { }
    public void OnStartTurn_AfterLog(BattleActionModel action, List<BattleUnitModel> targets, BATTLE_EVENT_TIMING timing) { }
    public void OnTryEvade(BattleActionModel action, BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnAttackCanceledByAbility(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void AfterRecheckTargetList(BattleActionModel action, bool valid, bool mainTargetAlive) { }
    public void OnStartDuel(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public void OnBeforeParryingOnce(BattleActionModel ownerAction, BattleActionModel oppoAction) { }
    public void OnBeforeParryingOnce_AfterLog(BattleActionModel ownerAction, BattleActionModel oppoAction) { }
    public void OnAfterParryingOnce_BeforeLog(PARRYING_RESULT reuslt, BattleActionModel ownerAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public void OnDuelAfter_BeforeLog() { }
    public void OnDuelAfter_AfterLog() { }
    public void OnWinParrying(BattleActionModel selfAction, BattleActionModel oppoAction) { }
    public void OnLoseParrying(BattleActionModel selfAction, BattleActionModel oppoAction) { }
    public void OnWinDuel(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing, int parryingCount, BattleLog_Parrying lastLogOrNull) { }
    public void OnLoseDuel(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public void BeforeBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnStartBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnCriticalIsActivated(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing, Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { }
    public void OnAttackConfirmed(BattleActionModel action, CoinModel coin, BattleUnitModel target, BATTLE_EVENT_TIMING timing, bool isCritical) { }
    public void BeforeGiveAttackDamage(BattleActionModel action, CoinModel coin, BattleUnitModel target, Il2CppSystem.Nullable<bool> isWinDuel, bool isCritical, BATTLE_EVENT_TIMING timing) { }
    public void OnSucceedAttack(BattleActionModel action, CoinModel coin, BattleUnitModel target, int finalDmg, int realDmg, int realHpDmg, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public void OnSucceedEvade(BattleActionModel attackerAction, BattleActionModel evadeAction, BATTLE_EVENT_TIMING timing) { }
    public void OnFailedEvade(BattleActionModel attackerAction, BattleActionModel evadeAction, BATTLE_EVENT_TIMING timing) { }
    public bool BeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing, out int newSkillID) { newSkillID = default; return default; }
    public int GetSkillLevelAdder(BattleActionModel action) { return default; }
    public void OnCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnStartCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public void OnEndCoin_BeforeLog(BattleActionModel action, CoinModel coin, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public void OnEndCoin_AfterLog(BattleActionModel action, CoinModel coin, bool isCritical, BATTLE_EVENT_TIMING timing) { }
    public void OnEndAttack(BattleActionModel action, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public void OnGiveBsGaugeUp(BattleActionModel action, CoinModel coin, BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, bool onExplosion) { }
    public void OnEndBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnEndBehave_Refresh(BattleActionModel action) { }
    public void OnEndTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void DoneWithAction(BattleActionModel action) { }
    public void AffectToReturnUnit(List<OnReleaseStandByOrOnReturnData> list) { }
    public void OnDiscarded(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public void OnKillTarget(BattleActionModel action, CoinModel coinOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public void OnBreakTarget(BattleActionModel action, CoinModel coinOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public void OnDestroyTargetPart(BattleActionModel action, CoinModel coinOrNull, BattleUnitModel_Abnormality_Part target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public int StackNextTurnAggroAdder() { return default; }
    public int GetSkillDefaultPower() { return default; }
    public List<CoinModel> GetCoinsUsableInDuel() { return default; }
    public List<CoinModel> GetAliveCoins() { return default; }
    public int GetSkillPowerAdder(BattleActionModel action, COIN_ROLL_TYPE rollType, List<CoinModel> coins) { return default; }
    public int GetExpectedSkillPowerAdder(BattleActionModel action, COIN_ROLL_TYPE rollType, SinActionModel expectedTargetSinActionOrNull) { return default; }
    public int GetEvadeSkillPowerAdder(BattleActionModel evadeAction, BattleActionModel attackerAction) { return default; }
    public int GetExpectedEvadeSkillPowerAdder(BattleActionModel evadeAction, BattleActionModel attackerAction) { return default; }
    public int GetCoinScaleAdder(BattleActionModel action, CoinModel coin, BattleActionModel oppoActionOrNull) { return default; }
    public int GetExpectedCoinScaleAdder(BattleActionModel action, CoinModel coin, COIN_ROLL_TYPE rollType, SinActionModel targetSinActionOrNull = null) { return default; }
    public int GetSkillPowerResultAdder(BattleActionModel action, BATTLE_EVENT_TIMING timing, CoinModel coinOrNull) { return default; }
    public int GetEvadeCoinScaleAdder(BattleActionModel evadeAction, BattleActionModel attackerAction, CoinModel coin) { return default; }
    public int GetExpectedEvadeCoinScaleAdder(BattleActionModel evadeAction, BattleActionModel attackerAction, CoinModel coin) { return default; }
    public int GetExpectedSkillPowerResultAdder(BattleActionModel action, BattleUnitModel expectedTargetOrNull, SinActionModel expectedTargetSinActionOrNull, BattleActionModel expectedOppoActionOrNull) { return default; }
    public int GetParryingResultAdder(BattleActionModel actorAction, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public int GetExpectedParryingResultAdder(BattleActionModel actorAction, int actorResult, BattleActionModel oppoActionOrNull, int oppoResult) { return default; }
    public int GetOpponentParryingResultAdder(BattleActionModel actorAction, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public int GetExpectedOpponentParryingResultAdder(BattleActionModel actorAction, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public float GetAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel target, bool isWinDuel, bool isCritical) { return default; }
    public float GetExpectedAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel targetOrNull, SinActionModel targetSinActionOrNull) { return default; }
    public int GetAttackDmgAdder(BattleActionModel action, CoinModel coin, BattleUnitModel target, bool isWinDuel) { return default; }
    public int GetExpectedAttackDmgAdder(BattleActionModel action, CoinModel coin, BattleUnitModel targetOrNull) { return default; }
    public int GetAttackHpDmgAdder(BattleUnitModel target, CoinModel coin, bool isWinDuel) { return default; }
    public int GetExpectedAttackHpDmgAdder(BattleUnitModel target, CoinModel coin, bool isWinDuel) { return default; }
    public float GetCriticalChanceMultiplier(BattleActionModel action) { return default; }
    public float GetCriticalChanceAdder(BattleActionModel action, CoinModel coin) { return default; }
    public bool OverwriteCriticalResult(BattleActionModel action, CoinModel coin, bool tempCritical, out Il2CppSystem.Nullable<bool> overwriteCriticalResult) { overwriteCriticalResult = default; return default; }
    public float GetCoinProb(UnitModel unit, float defaultProb) { return default; }
    public float GetCoinProb(BattleUnitModel unit, float defaultProb) { return default; }
    public CoinModel GetCoin(int index) { return default; }
    public CoinModel GetCoinByIndex(int index) { return default; }
    public CoinModel GetFirstCoin() { return default; }
    public void InitCoins() { }
    public void InitCoinResults() { }
    public void InitStaticData() { }
    public int GetStaticCoinNum() { return default; }
    public int GetHeadCoinNum() { return default; }
    public int GetTailCoinNum() { return default; }
    public int GetHitCoinNum() { return default; }
    public int GetUsableInDuelCoinNum() { return default; }
    public int GetGiveBuffStackAdder(BattleActionModel action, CoinModel coinOrNull, BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int stack) { return default; }
    public int GetUseBuffTurnAdder(BattleActionModel action, int turn, BUFF_UNIQUE_KEYWORD buf) { return default; }
    public int GetGiveBuffTurnAdder(BattleActionModel action, BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int turn) { return default; }
    public void ReRollCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public void ForcelyAddCoin(CoinModel newCoin) { }
    public void AddCoin(CoinModel newCoin) { }
    public void AddCoinByAbility(BattleActionModel action, CoinModel newCoin, BATTLE_EVENT_TIMING timing) { }
    public void CopyCoin(BattleActionModel action, int idx, BATTLE_EVENT_TIMING timing) { }
    public void CopyAllCoinModelAndAddToList(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public CoinModel RemoveCoinModelFromListByIndex(int idx) { return default; }
    public void RemoveAllTempCoins() { }
    public void DisableCoin(int idx) { }
    public void BeforeAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public bool IsRetreatSkill(BattleActionModel action) { return default; }
    public bool IsCommandRetreatSkill(BattleActionModel action) { return default; }
    public bool CanRollCoin(BattleActionModel action, CoinModel coin, out List<BUFF_UNIQUE_KEYWORD> lackOfBuffs, out bool forceToEndSkill) { lackOfBuffs = default; forceToEndSkill = default; return default; }
    public void OverrideCanDuel(bool value) { }
    public void OverrideTargetType(SKILL_TARGET_TYPE targetType) { }
    public bool CheckSkillGivingBuffCategory(UnitModel unit, BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public bool CheckPersonalitySkillSpecificType(UnitModel unit, SKILL_KEYWORD skilKeyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType) { return default; }
    public bool CheckSkillGivingBuff(UnitModel unit, BUFF_UNIQUE_KEYWORD buffKeyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public bool CheckSkillUsingBuff(BUFF_UNIQUE_KEYWORD buffKeyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool user, out bool turnUser) { user = default; turnUser = default; return default; }
    public void OverwriteTargetableList(BattleActionModel action, List<SinActionModel> targetableSlotListOrNull, List<BattleUnitModel> targetableUnitListOrNull, List<SinActionModel> addedSlotListOrNull) { }
    public int GetAdditionalActivateCountForDefenseSkill(BattleUnitModel owner) { return default; }
    public int ChangeAttackDamage(BattleActionModel action, BattleUnitModel target, CoinModel coin, int resultDmg, ref bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { return default; }
    public float GetGiveBsGaugeUpMultiplier(bool onGiveExplosion, BattleUnitModel target, BattleActionModel action, CoinModel coinOrNull) { return default; }
    public int GetGiveBsGaugeUpAdder(bool onGiveExplosion, BattleUnitModel target, BattleActionModel action, CoinModel coinOrNull) { return default; }
    public bool HasCoinOperatorType(OPERATOR_TYPE type) { return default; }
    public bool HasSuperCoin() { return default; }
    public void OnUseCoinConsume(BattleActionModel action, CoinModel coin, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public void OnAddCoinByAbility(BattleActionModel action, CoinModel newCoin, BATTLE_EVENT_TIMING timing) { }
    public void RightBeforeGiveBuffBySkill(BattleActionModel action, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
    public void RightAfterGiveBuffBySkill(BattleActionModel action, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int originalStack, int originalTurn, int resultStack, int resultTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical, CoinModel coinOrNull) { }
    public bool IsReusable(BattleActionModel action) { return default; }
    public bool IsChangeable(BattleActionModel action) { return default; }
    public bool BlockAddSinStock(BattleActionModel action) { return default; }
    public void AddTemporarySkillAbility(SkillAbility temporarySkillAbility) { }
    public void ClearTemporarySkillAbility() { }
    public void RemoveAllSpecificSkillAbility(Il2CppSystem.Type targetSkillAbility) { }
    public void AddCoinIgnoredTiming(BATTLE_EVENT_TIMING timing) { }
    public bool IsBlockingTargetBurstBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public bool IsBlockingTargetSinkingBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public COIN_RESULT GetForcedCoinResult(BattleActionModel action, Il2CppSystem.Nullable<bool> isParrying) { return default; }
    public bool OverwriteParryingResult(BattleActionModel actorAction, int tempActorResult, BattleActionModel oppoAction, int tempOppoResult, out Il2CppSystem.Nullable<int> overwriteResult) { overwriteResult = default; return default; }
    public bool TryGetOverwriteAtkBehaviour(CoinModel coin, out ATK_BEHAVIOUR atkBehaviour) { atkBehaviour = default; return default; }
    public Il2CppSystem.Nullable<int> OverrideCoinScale(CoinModel coin, int originScaleAdder) { return default; }
    public void OnAddBattleAction(BattleActionModel action, SinActionModel targetSinActionNullable) { }
    public void OnRemoveBattleAction(BattleActionModel action) { }
    public void OnSetExpectedTarget(BattleActionModel action, BattleActionModel targetAction) { }
    public bool IsRunUniqueAction(UniqueCutInTiming uniqueTiming, BattleActionModel thisAction, BattleActionModel mainAction, BattleActionModel oppoAction) { return default; }
    public static void Method_Internal_Static_Void_String_byref___c__DisplayClass40_0_0(string value, ref __c__DisplayClass40_0 P_1) { }
    public bool _ClearTemporarySkillAbility_b__267_0(SkillAbility x) { return default; }
}

using System;
using System.Runtime.InteropServices;
using Il2CppSystem.Collections.Generic;

public class SkillModelManager : Singleton<SkillModelManager>
{
    // Nested Structs
    [StructLayout(LayoutKind.Explicit)]
    public struct WinRateResult
    {
        // Fields
        [FieldOffset(0)]
        public int _pid_k__BackingField;

        [FieldOffset(4)]
        public int _eid_k__BackingField;

        [FieldOffset(8)]
        public float _winRate_k__BackingField;

        // Properties
        public int pid { get { return default; } set { } }
        public int eid { get { return default; } set { } }
        public float winRate { get { return default; } set { } }

        // Methods
        public WinRateResult(int playerSkillInstanceId, int enemySkillInstanceId, float resultWinningRate) { }
        public bool IsDefault() { return default; }
        public Il2CppSystem.Object BoxIl2CppObject() { return default; }
    }

    // Nested Classes
    public class SkillCalculationData : Il2CppSystem.Object
    {
        // Backing Field Properties
        public int _SelfId_k__BackingField { get { return default; } set { } }
        public int _OppoId_k__BackingField { get { return default; } set { } }
        public int _SelfAdder_k__BackingField { get { return default; } set { } }
        public int _SelfSkillPower_k__BackingField { get { return default; } set { } }
        public int _SelfLevel_k__BackingField { get { return default; } set { } }
        public int _SelfResultAdder_k__BackingField { get { return default; } set { } }
        public int _SelfParrying_k__BackingField { get { return default; } set { } }
        public int _OppoAdder_k__BackingField { get { return default; } set { } }
        public int _OppoSkillPower_k__BackingField { get { return default; } set { } }
        public int _OppoLevel_k__BackingField { get { return default; } set { } }
        public int _OppoResultAdder_k__BackingField { get { return default; } set { } }
        public int _OppoParrying_k__BackingField { get { return default; } set { } }
        public int _SelfLevelAdder_k__BackingField { get { return default; } set { } }
        public int _OppoLevelAdder_k__BackingField { get { return default; } set { } }
        public double _Prob_k__BackingField { get { return default; } set { } }

        // Properties
        public int SelfId { get { return default; } set { } }
        public int OppoId { get { return default; } set { } }
        public int SelfAdder { get { return default; } set { } }
        public int SelfSkillPower { get { return default; } set { } }
        public int SelfLevel { get { return default; } set { } }
        public int SelfResultAdder { get { return default; } set { } }
        public int SelfParrying { get { return default; } set { } }
        public int OppoAdder { get { return default; } set { } }
        public int OppoSkillPower { get { return default; } set { } }
        public int OppoLevel { get { return default; } set { } }
        public int OppoResultAdder { get { return default; } set { } }
        public int OppoParrying { get { return default; } set { } }
        public int SelfLevelAdder { get { return default; } set { } }
        public int OppoLevelAdder { get { return default; } set { } }
        public double Prob { get { return default; } set { } }

        // Methods
        public SkillCalculationData(BattleActionModel self, BattleActionModel opponent) : base(default(System.IntPtr)) { }
        public void SetProb(double prob) { }
        public bool UpdateData(BattleActionModel self, BattleActionModel opponent) { return default; }
        public SkillCalculationData(System.IntPtr pointer) : base(pointer) { }
    }

    // Static Properties
    public static int _CASE_COUNT_MAX { get { return default; } set { } }
    public static int _CACHE_SIZE { get { return default; } set { } }
    public static List<WinRateResult> _winRateCache { get { return default; } set { } }
    public static List<SkillCalculationData> _skillCalculationCache { get { return default; } set { } }

    // Methods
    public static int GetAllCoinResult_Min(int defaultPower, List<CoinModel> coinList) { return default; }
    public static int GetAllCoinResult_Max(int defaultPower, List<CoinModel> coinList) { return default; }
    public static int GetExpectedSkillPowerByOneCoin(int power, int scale, OPERATOR_TYPE operatorType, bool isHead) { return default; }
    public float GetExpectedWinRate(BattleActionModel selfAction, BattleActionModel oppoAction) { return default; }
    public SkillCalculationData TryGetCalculationData(BattleActionModel self, BattleActionModel opponent) { return default; }
    public double CalculateWinRate(BattleActionModel self, BattleActionModel opponent) { return default; }
    public static float CalculateExpectedWinrate(BattleActionModel selfAction, BattleActionModel oppoAction) { return default; }
    public static int GetSkillHashCode(BattleActionModel action) { return default; }
    public static float TryGetWinRate(BattleActionModel player, BattleActionModel opponent) { return default; }
    public static void ClearWinRateCache() { }
    public static int GetSelfAdder(BattleActionModel selfAction, BattleActionModel oppoAction) { return default; }
    public static int GetSkillLevel(BattleActionModel selfAction) { return default; }
    public static int GetSkillPowerResultAdder(BattleActionModel action, BattleActionModel oppoBattleActionModel) { return default; }
    public static int GetSkillPowerResultAdderByLevel(int selfLevel, int oppoLevel) { return default; }
    public static int GetParryingResultAdder(BattleActionModel selfAction, int selfResult, BattleActionModel oppoAction, int oppoResult, int selfSkillPowerResultAdder) { return default; }

    // Constructors
    public SkillModelManager() { }
    public SkillModelManager(System.IntPtr pointer) : base(pointer) { }
}

using System;
using Il2CppSystem.Collections.Generic;

[System.Serializable]
public class SkillStaticData : Il2CppSystem.Object
{
    // Nested Classes
    [System.Serializable]
    public sealed class __c : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr___9;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__69_2;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CheckDataLevel_b__69_2_Internal_Int32_SkillDataByLevel_SkillDataByLevel_0;

        // Properties
        public static __c __9 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<SkillDataByLevel> __9__69_2 { get { return default; } set { } }

        // Constructors
        public __c() : base(default(System.IntPtr)) { }
        public __c(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public int _CheckDataLevel_b__69_2(SkillDataByLevel x, SkillDataByLevel y) { return default; }
    }

    public sealed class __c__DisplayClass16_0 : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr_gacksung;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__IsChangedAtGacksungLevel_b__0_Internal_Boolean_SkillDataByLevel_0;

        // Properties
        public int gacksung { get { return default; } set { } }

        // Constructors
        public __c__DisplayClass16_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass16_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _IsChangedAtGacksungLevel_b__0(SkillDataByLevel x) { return default; }
    }

    public sealed class __c__DisplayClass33_0 : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr_gacksungLevel;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__IsDataExisted_b__0_Internal_Boolean_SkillDataByLevel_0;

        // Properties
        public int gacksungLevel { get { return default; } set { } }

        // Constructors
        public __c__DisplayClass33_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass33_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _IsDataExisted_b__0(SkillDataByLevel x) { return default; }
    }

    public sealed class __c__DisplayClass34_0 : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr_gacksungLevel;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__IsFormerDataExisted_b__0_Internal_Boolean_SkillDataByLevel_0;

        // Properties
        public int gacksungLevel { get { return default; } set { } }

        // Constructors
        public __c__DisplayClass34_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass34_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _IsFormerDataExisted_b__0(SkillDataByLevel x) { return default; }
    }

    public sealed class __c__DisplayClass68_0 : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr_availableLevel;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSkillDataIndexByGaksungLevel_b__0_Internal_Boolean_SkillDataByLevel_0;

        // Properties
        public int availableLevel { get { return default; } set { } }

        // Constructors
        public __c__DisplayClass68_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass68_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _GetSkillDataIndexByGaksungLevel_b__0(SkillDataByLevel x) { return default; }
    }

    public sealed class __c__DisplayClass69_0 : Il2CppSystem.Object
    {
        // Native Pointers
        private static readonly System.IntPtr NativeFieldInfoPtr_gaksungLevel;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CheckDataLevel_b__0_Internal_Boolean_SkillDataByLevel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CheckDataLevel_b__1_Internal_Boolean_SkillDataByLevel_0;

        // Properties
        public int gaksungLevel { get { return default; } set { } }

        // Constructors
        public __c__DisplayClass69_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass69_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _CheckDataLevel_b__0(SkillDataByLevel x) { return default; }
        public bool _CheckDataLevel_b__1(SkillDataByLevel x) { return default; }
    }

    // Native Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr_id;
    private static readonly System.IntPtr NativeFieldInfoPtr_textID;
    private static readonly System.IntPtr NativeFieldInfoPtr_skillTier;
    private static readonly System.IntPtr NativeFieldInfoPtr_skillData;
    private static readonly System.IntPtr NativeFieldInfoPtr_useUnlock;
    private static readonly System.IntPtr NativeFieldInfoPtr_isHiddenForUI;
    private static readonly System.IntPtr NativeFieldInfoPtr_requireIDList;
    private static readonly System.IntPtr NativeFieldInfoPtr_skillTagList;
    private static readonly System.IntPtr NativeFieldInfoPtr__skillType;
    private static readonly System.IntPtr NativeFieldInfoPtr_skillType;
    private static readonly System.IntPtr NativeFieldInfoPtr_canReuse;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_ID_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_TextID_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SkillTier_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsHiddenForUI_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_UseUnlock_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsChangedAtGacksungLevel_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SkillType_Protected_get_SKILL_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillTextData_Public_TextData_Skill_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillName_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillInfoRawText_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillFlavorText_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillInfo_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetConditionIDList_Public_List_1_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetConditionIDLevel_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillTags_Public_List_1_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillType_Public_SKILL_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsDataExisted_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsFormerDataExisted_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsDataExistedAtGacksung_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsReusable_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetIconID_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetInformationID_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttributeType_Public_ATTRIBUTE_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAtkType_Public_ATK_BEHAVIOUR_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDefenseType_Public_DEFENSE_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanDuel_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanChangeTarget_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTargetNum_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultSkillPower_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAbilityScript_Public_List_1_AbilityData_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMpUsage_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillLevelCorrection_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillTargetType_Public_SKILL_TARGET_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillActionScript_Public_String_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanTeamKill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoins_Public_List_1_SkillCoinData_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAreaSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetIsManyCoinSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSpecialDuelIndex_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoinNum_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoinOperationType_Public_OPERATOR_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoinScale_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillActionData_Public_List_1_SkillActionData_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillRange_Public_Single_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillAreaRange_Public_Single_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsRandomAreaAttack_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillMotion_Public_MOTION_DETAIL_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewType_Public_VIEW_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetParryingCloseType_Public_PARRYING_CLOSE_TYPE_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetImportanceLevel_Public_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAdditionalSkillKeywordList_Public_List_1_SKILL_KEYWORD_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillDataIndexByGaksungLevel_Private_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckDataLevel_Private_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Properties
    public int id { get { return default; } set { } }
    public int textID { get { return default; } set { } }
    public int skillTier { get { return default; } set { } }
    public List<SkillDataByLevel> skillData { get { return default; } set { } }
    public bool useUnlock { get { return default; } set { } }
    public bool isHiddenForUI { get { return default; } set { } }
    public List<string> requireIDList { get { return default; } set { } }
    public List<string> skillTagList { get { return default; } set { } }
    public SKILL_TYPE _skillType { get { return default; } set { } }
    public string skillType { get { return default; } set { } }
    public bool canReuse { get { return default; } set { } }
    public int ID { get { return default; } }
    public int TextID { get { return default; } }
    public int SkillTier { get { return default; } }
    public bool IsHiddenForUI { get { return default; } }
    public bool UseUnlock { get { return default; } }
    public SKILL_TYPE SkillType { get { return default; } }

    // Constructors
    public SkillStaticData() : base(default(System.IntPtr)) { }
    public SkillStaticData(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public bool IsChangedAtGacksungLevel(int gacksung) { return default; }
    public TextData_Skill GetSkillTextData() { return default; }
    public string GetSkillName(int gaksungLevel) { return default; }
    public string GetSkillInfoRawText(int gaksungLevel) { return default; }
    public string GetSkillFlavorText(int gacksungLevel) { return default; }
    public string GetSkillInfo(int gaksungLevel) { return default; }
    public List<string> GetConditionIDList() { return default; }
    public int GetConditionIDLevel() { return default; }
    public List<string> GetSkillTags() { return default; }
    public SKILL_TYPE GetSkillType() { return default; }
    public bool IsDataExisted(int gacksungLevel) { return default; }
    public bool IsFormerDataExisted(int gacksungLevel) { return default; }
    public bool IsDataExistedAtGacksung(int gacksungLevel) { return default; }
    public bool IsReusable() { return default; }
    public string GetIconID(int gaksungLevel) { return default; }
    public int GetInformationID(int gaksungLevel) { return default; }
    public ATTRIBUTE_TYPE GetAttributeType(int gaksungLevel) { return default; }
    public ATK_BEHAVIOUR GetAtkType(int gaksungLevel) { return default; }
    public DEFENSE_TYPE GetDefenseType(int gaksungLevel) { return default; }
    public bool CanDuel(int gaksungLevel) { return default; }
    public bool CanChangeTarget(int gaksungLevel) { return default; }
    public int GetTargetNum(int gaksungLevel) { return default; }
    public int GetDefaultSkillPower(int gaksungLevel) { return default; }
    public List<AbilityData> GetAbilityScript(int gaksungLevel) { return default; }
    public int GetMpUsage(int gaksungLevel) { return default; }
    public int GetSkillLevelCorrection(int gaksungLevel) { return default; }
    public SKILL_TARGET_TYPE GetSkillTargetType(int gaksungLevel) { return default; }
    public string GetSkillActionScript(int gaksungLevel) { return default; }
    public bool CanTeamKill(int gaksungLevel) { return default; }
    public List<SkillCoinData> GetCoins(int gaksungLevel) { return default; }
    public bool IsAreaSkill(int gaksungLevel) { return default; }
    public bool GetIsManyCoinSkill(int gaksungLevel) { return default; }
    public int GetSpecialDuelIndex() { return default; }
    public int GetCoinNum(int gaksungLevel) { return default; }
    public OPERATOR_TYPE GetCoinOperationType(int gaksungLevel) { return default; }
    public int GetCoinScale(int gaksungLevel) { return default; }
    public List<SkillActionData> GetSkillActionData(int gaksungLevel) { return default; }
    public float GetSkillRange(int gaksungLevel) { return default; }
    public float GetSkillAreaRange(int gaksungLevel) { return default; }
    public bool IsRandomAreaAttack(int gaksungLevel) { return default; }
    public MOTION_DETAIL GetSkillMotion(int gaksungLevel) { return default; }
    public VIEW_TYPE GetViewType(int gaksungLevel) { return default; }
    public PARRYING_CLOSE_TYPE GetParryingCloseType(int gaksungLevel) { return default; }
    public int GetImportanceLevel(int gaksungLevel) { return default; }
    public List<SKILL_KEYWORD> GetAdditionalSkillKeywordList(int gaksungLevel) { return default; }
    public int GetSkillDataIndexByGaksungLevel(int gaksungLevel) { return default; }
    public int CheckDataLevel(int gaksungLevel) { return default; }
}
public class SkillStaticDataList : Il2CppSystem.Object
{
    // Native Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr_list;
    private static readonly System.IntPtr NativeFieldInfoPtr_dict;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Void_List_1_JSONNode_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetData_Public_SkillStaticData_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetList_Public_List_1_SkillStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Properties
    public List<SkillStaticData> list { get { return default; } set { } }
    public Dictionary<int, SkillStaticData> dict { get { return default; } set { } }

    // Constructors
    public SkillStaticDataList() : base(default(System.IntPtr)) { }
    public SkillStaticDataList(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public void Init(List<JSONNode> nodeList) { }
    public SkillStaticData GetData(int id) { return default; }
    public List<SkillStaticData> GetList() { return default; }
}

using System;
using System.Collections.Generic;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class PassiveAbility : AbilityBase
{
    // Section Nested Classes
    public sealed class __c__DisplayClass31_0 : Il2CppSystem.Object
    {
        // Fields
        private static readonly System.IntPtr NativeFieldInfoPtr_attributeType;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CheckActiveCondition_b__0_Internal_Boolean_PassiveConditionStaticData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CheckActiveCondition_b__1_Internal_Boolean_PassiveConditionStaticData_0;

        // Properties
        public ATTRIBUTE_TYPE attributeType { get; set; }

        // Constructors
        public __c__DisplayClass31_0() { }
        public __c__DisplayClass31_0(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public bool _CheckActiveCondition_b__0(PassiveConditionStaticData x) { return default; }
        public bool _CheckActiveCondition_b__1(PassiveConditionStaticData x) { return default; }
    }

    // Section Fields
    private static readonly System.IntPtr NativeFieldInfoPtr__id;
    private static readonly System.IntPtr NativeFieldInfoPtr__owner;
    private static readonly System.IntPtr NativeFieldInfoPtr__faction;
    private static readonly System.IntPtr NativeFieldInfoPtr__status;
    private static readonly System.IntPtr NativeFieldInfoPtr__isActivated;
    private static readonly System.IntPtr NativeFieldInfoPtr__isActivatedThisTurn;
    private static readonly System.IntPtr NativeFieldInfoPtr__isActivatedfOnThisBattle;
    private static readonly System.IntPtr NativeFieldInfoPtr_attributeResonanceCondition;
    private static readonly System.IntPtr NativeFieldInfoPtr_attributeStockCondition;
    private static readonly System.IntPtr NativeFieldInfoPtr_controlValueList;
    private static readonly System.IntPtr NativeMethodInfoPtr_get__abilitySourceType_Protected_Virtual_get_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get__damageSourceType_Protected_Virtual_get_DAMAGE_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_ShowOnLeftPassiveUI_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get__showOnLeftPassiveUI_Protected_Virtual_New_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsHide_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get__isHide_Protected_Virtual_New_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Void_BattleUnitModel_List_1_PassiveConditionStaticData_List_1_PassiveConditionStaticData_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetID_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetEgoID_Public_Virtual_New_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetID_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetOwnerFaction_Public_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentFaction_Public_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetOwner_Public_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryGetControlValue_Public_Virtual_New_Boolean_Int32_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckActiveCondition_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPassiveActivated_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUpdateStatus_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPassiveActiveStatus_Public_PASSIVE_STATUS_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckStatus_Protected_Virtual_New_PASSIVE_STATUS_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAbilityActivated_Protected_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnit_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnit_After_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnitPart_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_After_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddUnitView_Public_Virtual_New_Void_BattleUnitView_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageStart_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWaveStart_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_After_Event_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_After_Event_DeadOrRetreated_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_After_RelatedSlotState_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnToField_Public_Virtual_New_Void_Int32_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnToFieldOtherUnit_Public_Virtual_New_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnToFieldOtherUnit_DeadOrRetreated_Public_Virtual_New_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReleaseStandByOtherUnit_DeadOrRetreated_Public_Virtual_New_Void_BattleUnitModel_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReleaseStandByOtherUnit_Public_Virtual_New_Void_BattleUnitModel_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReleaseStandByOtherUnit_RegerdlessActivated_Public_Virtual_New_Void_BattleUnitModel_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCreateOrReturnToSupportUnitOnPrepare_Public_Virtual_New_Void_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReleaseStandBy_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPanicOrLowMorale_Public_Virtual_New_Void_PANIC_LEVEL_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCompleteCommand_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeCompleteCommand_Public_Virtual_New_Boolean_BattleActionModel_BATTLE_EVENT_TIMING_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnChangeSkillBeforeCompleteCommand_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartRunBattle_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleStart_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleEnd_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeTurn_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartTurn_BeforeLog_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartTurn_AfterLog_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnResult_OnAction_Public_Virtual_New_Void_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnResult_OnParrying_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterParryingOnce_BeforeLog_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterParryingOnce_AfterLog_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWinParrying_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnLoseParrying_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDuelAfter_BeforeLog_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWinDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnLoseDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnLoseDuelOtherUnit_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeGiveAttackDamage_Public_Virtual_New_Void_BattleActionModel_CoinModel_BattleUnitModel_Boolean_Nullable_1_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnGiveHpDamage_Public_Virtual_New_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnGiveMpDamage_Public_Virtual_New_Void_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeMpDmg_SinBuff_Public_Virtual_New_Void_Int32_BATTLE_EVENT_TIMING_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeAttack_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCriticalActivated_Public_Virtual_New_Void_BattleActionModel_CoinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeStartCoin_Public_Virtual_New_Void_BattleActionModel_CoinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartCoin_Public_Virtual_New_Void_BattleActionModel_CoinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndCoin_BeforeLog_Public_Virtual_New_Void_BattleActionModel_CoinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndCoin_AfterLog_Public_Virtual_New_Void_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnSucceedEvade_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnGiveBuffTrigger_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightBeforeLosingBuff_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAttackConfirmed_Public_Virtual_New_Void_BattleActionModel_CoinModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnKillTarget_Public_Virtual_New_Void_BattleActionModel_BattleUnitModel_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartBehaviour_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnSucceedAttack_Public_Virtual_New_Void_BattleActionModel_CoinModel_BattleUnitModel_Int32_Int32_Int32_Boolean_Nullable_1_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRollOneCoin_AfterAttack_Public_Virtual_New_Void_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttack_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttackOtherUnit_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttackPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndBehaviour_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndBehave_Refresh_Public_Virtual_New_Void_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndTurn_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnActivateImmortality_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnActivateAbnormalityImmortality_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnActivateOtherUnitBurstReactive_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_BattleUnitModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBurstReactiveActivatedAnyUnit_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddShield_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReduceShield_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_Int32_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDestroyShield_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDestoryShieldPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BATTLE_EVENT_TIMING_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRecoverBreak_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnGiveBsGaugeUp_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_Boolean_ABILITY_SOURCE_TYPE_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeTakeAttackDamage_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforePartTakeAttackDamage_Public_Virtual_New_Void_BattleUnitModel_Abnormality_BattleUnitModel_Abnormality_Part_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackDamage_Public_Virtual_New_Void_BattleActionModel_CoinModel_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackDamagePart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BattleActionModel_CoinModel_Int32_BATTLE_EVENT_TIMING_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartEnemyAttack_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_Nullable_1_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndEnemyAttack_Public_Virtual_New_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeDefense_Public_Virtual_New_Void_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_Disappeared_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRetreat_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_After_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Refresh_OnRoundEndAfter_Protected_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateActiveConditionWithoutEffect_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageEnd_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightBeforeGiveBuffBySkill_Public_Virtual_New_Void_SkillModel_CoinModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterGiveBuffBySkill_Public_Virtual_New_Void_BattleActionModel_SkillModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_Int32_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterTakeBuffBySkill_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_SkillModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_Nullable_1_Boolean_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightBeforeOtherUnitGiveBuffBySkill_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_SkillModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterOtherUnitGiveBuffBySkill_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_SkillModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterAnyUnitGetAnyBuff_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_BattleUnitModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterLosingBuff_Public_Virtual_New_Void_Int32_Int32_BuffInfo_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnSucceedToGiveSwitchToSpecialVibration_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_Int32_Boolean_BATTLE_EVENT_TIMING_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterGetAnyBuff_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_BattleActionModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterGetAnyBuffAtPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BUFF_UNIQUE_KEYWORD_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterDestroyAnyBuffAtPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BuffInfo_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnOtherPartDestroyed_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPartDestroyed_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPartBreaked_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPartRecoverBreak_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRegenerate_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPartRegenerate_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnZeroHp_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDie_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBreak_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_BATTLE_EVENT_TIMING_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEnemyBrokenByAttacker_Public_Virtual_New_Void_BattleActionModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieOtherUnit_Retreated_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieOtherUnit_Disappeared_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRetreatOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRetreatOtherUnit_Retreated_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBreakOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardSinOtherUnit_Public_Virtual_New_Void_BattleUnitModel_UnitSinModel_BATTLE_EVENT_TIMING_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardSin_Public_Virtual_New_Void_UnitSinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDisappeared_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnFromDisappeared_Public_Virtual_New_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnVibrationExplosion_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BattleActionModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnVibrationExplosionOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BattleActionModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackDamageOtherUnit_Public_Virtual_New_Void_BattleActionModel_Int32_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBuffStackBySkill_Public_Virtual_New_Void_BattleActionModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBloodDinnerUnit_Public_Virtual_New_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsTargetable_Public_Virtual_New_Boolean_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsTargetableParts_Public_Virtual_New_Boolean_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanBeChangedTarget_Public_Virtual_New_Boolean_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanGiveConcentratedAttack_Public_Virtual_New_Boolean_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanTakeSupportiveDefense_Public_Virtual_New_Boolean_BattleUnitModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsRegeneratable_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SpreadHpDmgToAbnormality_Public_Virtual_New_Boolean_Int32_BattleUnitModel_BattleActionModel_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SpreadHpDmgFromPart_Public_Virtual_New_Boolean_AB_PART_TYPE_Int32_BattleUnitModel_BattleActionModel_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckImmortal_Public_Virtual_New_Boolean_BATTLE_EVENT_TIMING_Int32_Boolean_BUFF_UNIQUE_KEYWORD_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAbnormalityImmortal_Public_Virtual_New_Boolean_BATTLE_EVENT_TIMING_Int32_Boolean_BUFF_UNIQUE_KEYWORD_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckImmortalOtherUnit_Public_Virtual_New_Boolean_BattleUnitModel_Int32_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnGiveImmortalState_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetInitBuffMaxStackAdder_Public_Virtual_New_Int32_BattleUnitModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetInitBuffMaxTurnAdder_Public_Virtual_New_Int32_BattleUnitModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffTurnAdderOtherUnit_Public_Virtual_New_Int32_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGiveBuffTurnAdder_Public_Virtual_New_Int32_BattleActionModel_SkillModel_CoinModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffStackAdder_Public_Virtual_New_Int32_BattleActionModel_SkillModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffTurnAdder_Public_Virtual_New_Int32_BattleActionModel_SkillModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAggroAdder_Public_Virtual_New_Int32_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttackWeightAdder_Public_Virtual_New_Int32_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMentalSystemResultIncreaseAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMentalSystemResultDecreaseAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGiveBuffStackAdder_Public_Virtual_New_Int32_BattleActionModel_SkillModel_CoinModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_BATTLE_EVENT_TIMING_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUseBuffTurnAdder_Public_Virtual_New_Int32_BattleActionModel_SkillModel_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffStackMultiplier_Public_Virtual_New_Single_SkillModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffTurnMultiplier_Public_Virtual_New_Single_SkillModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSinBuffDamageAdder_Public_Virtual_New_Int32_BUFF_UNIQUE_KEYWORD_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSinBuffDamageMultiplier_Public_Virtual_New_Single_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnActivateSinBuffEffect_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_BattleUnitModel_BattleActionModel_BATTLE_EVENT_TIMING_Boolean_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnActivateOtherUnitSinBuffEffect_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BattleUnitModel_Int32_BattleActionModel_BATTLE_EVENT_TIMING_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IgnoreSinBuffHpDamage_Public_Virtual_New_Boolean_BUFF_UNIQUE_KEYWORD_Int32_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnIgnoreSinBuffHpDamage_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxBuffStackAdder_Public_Virtual_New_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxBuffTurnAdder_Public_Virtual_New_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeHpHealMultiplier_Public_Virtual_New_Single_BattleUnitModel_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeHpHealMultiplierPart_Public_Virtual_New_Single_BattleUnitModel_Abnormality_Part_BattleUnitModel_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeHpHealAdder_Public_Virtual_New_Int32_BattleUnitModel_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGiveBsGaugeUpMultiplier_Public_Virtual_New_Single_Boolean_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBsGaugeUpMultiplier_Public_Virtual_New_Single_Boolean_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillPoolCountAdder_Public_Virtual_New_Int32_Int32_UnitAttribute_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanTeamKill_Public_Virtual_New_Boolean_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsActionable_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeResistOnBreak_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeResistOnBreak_Part_Public_Virtual_New_Boolean_BattleUnitModel_Abnormality_Part_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanPickSkill_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IgnoreCheckBreak_Public_Virtual_New_Boolean_DAMAGE_SOURCE_TYPE_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IgnoreBreak_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IgnoreBreakExceptForcedCase_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IgnorePanic_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanOverwritePanicType_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsOverwriteTargetList_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteTargetableList_Public_Virtual_New_Void_List_1_SinActionModel_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPrimeTargets_Public_Virtual_New_List_1_PrimeTargetData_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartPhase_Public_Virtual_New_Void_PHASE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasFakeDead_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanCreateEmptySlot_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanCreateEmptySlotPart_Public_Virtual_New_Boolean_BattleUnitModel_Abnormality_Part_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetActionSlotAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHpAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHpMultiplier_Public_Virtual_New_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHpMultiplierPartToAbnormality_Public_Virtual_New_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHpAdderPart_Public_Virtual_New_Int32_BattleUnitModel_Abnormality_Part_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanTakeMpHeal_Public_Virtual_New_Boolean_BattleUnitModel_Int32_ABILITY_SOURCE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterTryTakeHpHeal_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeTryTakeMpHeal_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterTryTakeMpHeal_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeedAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxSpeedAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMinSpeedAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UseOnlyDefaultMinSpeed_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UseOnlyDefaultMaxSpeed_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckLoseBuffStackAndTurn_Public_Virtual_New_Void_BuffInfo_byref_Int32_byref_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckUnitGivingBuffCategory_Public_Virtual_New_Boolean_BUFF_CATEGORY_KEYWORD_GIVING_BUFF_SKILL_TARGET_TYPE_byref_Boolean_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckUnitGivingBuffKeyword_Public_Virtual_New_Boolean_BUFF_UNIQUE_KEYWORD_GIVING_BUFF_SKILL_TARGET_TYPE_byref_Boolean_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckSkillGivingBuffCategory_Public_Virtual_New_Boolean_BattleActionModel_BUFF_CATEGORY_KEYWORD_GIVING_BUFF_SKILL_TARGET_TYPE_byref_Boolean_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckSkillGivingBuff_Public_Virtual_New_Boolean_BattleActionModel_BUFF_UNIQUE_KEYWORD_GIVING_BUFF_SKILL_TARGET_TYPE_byref_Boolean_byref_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoinScaleAdder_Public_Virtual_New_Int32_BattleActionModel_BattleActionModel_CoinModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedCoinScaleAdder_Public_Virtual_New_Int32_BattleActionModel_CoinModel_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetParryingResultAdder_Public_Virtual_New_Int32_BattleActionModel_Int32_BattleActionModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedParryingResultAdder_Public_Virtual_New_Int32_BattleActionModel_Int32_BattleActionModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentParryingResultAdder_Public_Virtual_New_Int32_BattleActionModel_Int32_BattleActionModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedOpponentParryingResultAdder_Public_Virtual_New_Int32_BattleActionModel_Int32_BattleActionModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillPowerAdder_Public_Virtual_New_Int32_BattleActionModel_COIN_ROLL_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedSkillPowerAdder_Public_Virtual_New_Int32_BattleActionModel_List_1_BattleActionModel_COIN_ROLL_TYPE_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillPowerResultAdder_Public_Virtual_New_Int32_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedSkillPowerResultAdder_Public_Virtual_New_Int32_BattleActionModel_List_1_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAtkResistAdder_Public_Virtual_New_Single_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAtkResistMultiplier_Public_Virtual_New_Single_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteAtkDefaultResist_Public_Virtual_New_Nullable_1_Single_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteAtkResist_Public_Virtual_New_Nullable_1_Single_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttackAdder_Public_Virtual_New_Int32_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDefenseMultiplier_Public_Virtual_New_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitDefaultLevelAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDefenseAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitDefenseAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttributeResistAdder_Public_Virtual_New_Single_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttributeResistMultiplier_Public_Virtual_New_Single_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteAttributeDefaultResist_Public_Virtual_New_Nullable_1_Single_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteAttributeResist_Public_Virtual_New_Nullable_1_Single_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteMaxBuffStack_Public_Virtual_New_Nullable_1_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteMaxBuffTurn_Public_Virtual_New_Nullable_1_Int32_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteSkillID_Public_Virtual_New_Nullable_1_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteSpeed_Public_Virtual_New_Nullable_1_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CanChangeMainTargetRegardlessSpeed_Public_Virtual_New_Boolean_BattleUnitModel_BattleActionModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttackDmgMultiplier_Public_Virtual_New_Single_BattleActionModel_CoinModel_BattleUnitModel_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedAttackDmgMultiplier_Public_Virtual_New_Single_BattleActionModel_CoinModel_BattleUnitModel_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeAttackDmgMultiplier_Public_Virtual_New_Single_BattleActionModel_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedTakeAttackDmgMultiplier_Public_Virtual_New_Single_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttackDmgAdder_Public_Virtual_New_Int32_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedAttackDmgAdder_Public_Virtual_New_Int32_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeAttackDmgAdder_Public_Virtual_New_Int32_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttackHpDmgAdder_Public_Virtual_New_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedAttackHpDmgAdder_Public_Virtual_New_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeHpDmgAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExpectedTakeHpDmgAdder_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeAttackDamage_Public_Virtual_New_Int32_BattleActionModel_BattleUnitModel_CoinModel_Int32_byref_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsChangeAttackDamage_Public_Virtual_New_Boolean_BattleActionModel_BattleUnitModel_CoinModel_Int32_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeTakeDamage_Public_Virtual_New_Int32_BattleActionModel_CoinModel_Int32_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsChangeTakeDamage_Public_Virtual_New_Boolean_BattleActionModel_CoinModel_Int32_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeMpDamage_Public_Virtual_New_Int32_Int32_BattleActionModel_BASE_MENTAL_CONDITION_BUFF_UNIQUE_KEYWORD_AbilityBase_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsChangeMpDamage_Public_Virtual_New_Boolean_Int32_BattleActionModel_BASE_MENTAL_CONDITION_BUFF_UNIQUE_KEYWORD_AbilityBase_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetHpHealMultiplier_Public_Virtual_New_Single_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCriticalChanceAdder_Public_Virtual_New_Single_Dictionary_2_BUFF_UNIQUE_KEYWORD_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCriticalDamageRatioResultMultiplier_Public_Virtual_New_Single_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeHpDamage_Public_Virtual_New_Void_Int32_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeHpDamagePart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_Int32_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeHpDamageOtherUnit_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BattleUnitModel_BattleActionModel_List_1_BattleUnitModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTryTakeHpDamage_Public_Virtual_New_Void_Int32_Int32_BattleActionModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackConfirmed_Public_Virtual_New_Void_BattleActionModel_CoinModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteAtkResistWhenDestroyed_Public_Virtual_New_Nullable_1_Single_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnChangeHp_Public_Virtual_New_Void_Int32_Int32_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnChangeMp_Public_Virtual_New_Void_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnChangeMpOther_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeMpDamage_Public_Virtual_New_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeMpDamageOther_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterTryTakeMpHealOther_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBuffTurnBySkill_Public_Virtual_New_Void_SkillModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBuff_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BeforeUseBuff_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCoinProbAdder_Public_Virtual_New_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteCoinProb_Public_Virtual_New_Boolean_BattleUnitModel_SkillModel_byref_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPickSkills_Public_Virtual_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddActionToPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddCoinByAbility_Public_Virtual_New_Void_BattleActionModel_CoinModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterDestroyAnyBuff_Public_Virtual_New_Void_BuffInfo_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckIfTurnToCorpesOnDie_Public_Virtual_New_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCanceledByLackOfBuffsAtStartCoin_Public_Virtual_New_Void_BattleActionModel_CoinModel_List_1_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckOverwriteGettingBuff_Public_Virtual_New_Void_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_byref_BUFF_UNIQUE_KEYWORD_byref_Int32_byref_Int32_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsAllowedToGiveBuff_Public_Virtual_New_Boolean_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BlockGivingBuff_Public_Virtual_New_Boolean_BattleActionModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Nullable_1_Int32_CoinModel_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnFailedToGetBuff_Public_Virtual_New_Void_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterFailingGetAnyBuff_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleUnitModel_BattleActionModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnFailedToGiveBuff_Public_Virtual_New_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseCoinConsume_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_CoinModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwritePartSpeed_Public_Virtual_New_Nullable_1_Int32_Int32_BattleUnitModel_Abnormality_Part_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockingSinkingBuffEffectReact_Public_Virtual_New_Boolean_Int32_Int32_BattleActionModel_CoinModel_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockingTargetSinkingBuffEffectReact_Public_Virtual_New_Boolean_BattleUnitModel_Int32_Int32_BattleActionModel_CoinModel_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OverwriteCanDuel_Public_Virtual_New_Nullable_1_Boolean_BattleActionModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockingBurstBuffEffectReact_Public_Virtual_New_Boolean_Int32_Int32_BattleActionModel_CoinModel_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockingTargetBurstBuffEffectReact_Public_Virtual_New_Boolean_BattleUnitModel_Int32_Int32_BattleActionModel_CoinModel_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BlockLoseBuffByReactWithAction_Public_Virtual_New_Boolean_BattleUnitModel_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_Nullable_1_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BlockLoseBuffStack_Public_Virtual_New_Boolean_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BlockLoseBuffTurn_Public_Virtual_New_Boolean_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ModifyMpChangeValue_Public_Virtual_New_Boolean_Int32_Int32_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddBattleAction_Public_Virtual_New_Void_SinActionModel_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRemoveBattleAction_Public_Virtual_New_Void_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsRunUniqueAction_Public_Virtual_New_Boolean_UniqueCutInTiming_BattleActionModel_BattleActionModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

    // Section Properties
    public int _id { get; set; }
    public BattleUnitModel _owner { get; set; }
    public UNIT_FACTION _faction { get; set; }
    public PASSIVE_STATUS _status { get; set; }
    public bool _isActivated { get; set; }
    public bool _isActivatedThisTurn { get; set; }
    public Il2CppSystem.Nullable<bool> _isActivatedfOnThisBattle { get; set; }
    public List<PassiveConditionStaticData> attributeResonanceCondition { get; set; }
    public List<PassiveConditionStaticData> attributeStockCondition { get; set; }
    public List<int> controlValueList { get; set; }
    public override ABILITY_SOURCE_TYPE _abilitySourceType { get; }
    public override DAMAGE_SOURCE_TYPE _damageSourceType { get; }
    public bool ShowOnLeftPassiveUI { get; }
    public virtual bool _showOnLeftPassiveUI { get; }
    public bool IsHide { get; }
    public virtual bool _isHide { get; }

    // Section Constructors
    public PassiveAbility() { }
    public PassiveAbility(System.IntPtr pointer) : base(pointer) { }

    // Section Methods
    public void Init(BattleUnitModel owner, List<PassiveConditionStaticData> resonanceConditionList, List<PassiveConditionStaticData> stockConditionList, List<int> controlValueList) { }
    public void SetID(int id) { }
    public virtual void SetEgoID(int egoId) { }
    public virtual void Init() { }
    public int GetID() { return default; }
    public UNIT_FACTION GetOwnerFaction() { return default; }
    public UNIT_FACTION GetOpponentFaction() { return default; }
    public BattleUnitModel GetOwner() { return default; }
    public virtual bool TryGetControlValue(int index, out int value) { value = default; return default; }
    public void CheckActiveCondition() { }
    public void OnPassiveActivated() { }
    public virtual void OnUpdateStatus() { }
    public virtual bool IsActive() { return default; }
    public PASSIVE_STATUS GetPassiveActiveStatus() { return default; }
    public virtual PASSIVE_STATUS CheckStatus() { return default; }
    public void OnAbilityActivated() { }
    public virtual void OnAddUnit(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnAddUnit_After(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnAddUnitPart(BattleUnitModel part, BATTLE_EVENT_TIMING timing) { }
    public virtual void Init_After() { }
    public virtual void OnAddUnitView(BattleUnitView view) { }
    public virtual void OnStageStart(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnWaveStart(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRoundStart_After_Event(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRoundStart_After_Event_DeadOrRetreated(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRoundStart_After_RelatedSlotState(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnReturnToField(int retreatTurn, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnReturnToFieldOtherUnit(BattleUnitModel returnUnit, int retreatTurn, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnReturnToFieldOtherUnit_DeadOrRetreated(BattleUnitModel returnUnit, int retreatTurn, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnReleaseStandByOtherUnit_DeadOrRetreated(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
    public virtual void OnReleaseStandByOtherUnit(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
    public virtual void OnReleaseStandByOtherUnit_RegerdlessActivated(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
    public virtual void OnCreateOrReturnToSupportUnitOnPrepare(List<BattleUnitModel> addedUnits) { }
    public virtual void OnReleaseStandBy(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnPanicOrLowMorale(PANIC_LEVEL level, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnCompleteCommand(BATTLE_EVENT_TIMING timing) { }
    public virtual bool BeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing, out int newSkillID) { newSkillID = default; return default; }
    public virtual void OnChangeSkillBeforeCompleteCommand(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartRunBattle() { }
    public virtual void OnBattleStart(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBattleEnd(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBeforeTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartTurn_BeforeLog(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartTurn_AfterLog(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnResult_OnAction(BattleActionModel action, CoinModel coin) { }
    public virtual void OnResult_OnParrying(BattleActionModel action, BattleActionModel oppoAction, CoinModel coin) { }
    public virtual void OnAfterParryingOnce_BeforeLog(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnAfterParryingOnce_AfterLog(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnWinParrying(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnLoseParrying(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDuelAfter_BeforeLog(BattleActionModel selfAction, BattleActionModel oppoAction, int parryingCount, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnWinDuel(BattleActionModel selfAction, BattleActionModel oppoAction, int parryingCount, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnLoseDuel(BattleActionModel selfAction, BattleActionModel oppoAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnLoseDuelOtherUnit(BattleActionModel loserAction, BattleActionModel winnerAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void BeforeGiveAttackDamage(BattleActionModel action, CoinModel coin, BattleUnitModel target, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnGiveHpDamage(BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnGiveMpDamage(BattleUnitModel target, int value) { }
    public virtual void OnTakeMpDmg_SinBuff(int value, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void BeforeAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnCriticalActivated(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBeforeStartCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartCoin(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndCoin_BeforeLog(BattleActionModel action, CoinModel coin, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndCoin_AfterLog(BattleActionModel action, CoinModel coin) { }
    public virtual void OnSucceedEvade(BattleActionModel evadeAction, BattleActionModel attackAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnGiveBuffTrigger(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public virtual void RightBeforeLosingBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnAttackConfirmed(BattleActionModel action, CoinModel coin, BattleUnitModel target, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnKillTarget(BattleActionModel actionOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnStartBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnSucceedAttack(BattleActionModel action, CoinModel coin, BattleUnitModel target, int finalDmg, int realDmg, int realHpDmg, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRollOneCoin_AfterAttack(BattleActionModel action, CoinModel coin) { }
    public virtual void OnEndAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndAttackOtherUnit(BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndAttackPart(BattleUnitModel_Abnormality_Part part, BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndBehaviour(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndBehave_Refresh(BattleActionModel action) { }
    public virtual void OnEndTurn(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnActivateImmortality(BattleUnitModel immortalActivator, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null) { }
    public virtual void OnActivateAbnormalityImmortality(BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull = null) { }
    public virtual void OnActivateOtherUnitBurstReactive(BUFF_UNIQUE_KEYWORD keyword, BattleUnitModel buffOwner, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBurstReactiveActivatedAnyUnit(BattleUnitModel buffOwner, BUFF_UNIQUE_KEYWORD keyword, int loseStack, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, BattleUnitModel giverOrNull) { }
    public virtual void OnAddShield(BATTLE_EVENT_TIMING timing, int value) { }
    public virtual void OnReduceShield(BATTLE_EVENT_TIMING timing, int old, int value, BattleUnitModel attackerOrNull) { }
    public virtual void OnDestroyShield(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDestoryShieldPart(BattleUnitModel_Abnormality_Part part, BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull) { }
    public virtual void OnRecoverBreak(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnGiveBsGaugeUp(BattleUnitModel giver, BattleUnitModel target, int value, BATTLE_EVENT_TIMING timing, bool onExplosion, ABILITY_SOURCE_TYPE abilitySrc, BattleActionModel actionOrNull) { }
    public virtual void BeforeTakeAttackDamage(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void BeforePartTakeAttackDamage(BattleUnitModel_Abnormality abnormality, BattleUnitModel_Abnormality_Part part, BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnTakeAttackDamage(BattleActionModel action, CoinModel coin, int totalDmg, int hpDmg, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnTakeAttackDamagePart(BattleUnitModel_Abnormality_Part part, BattleActionModel attackerAction, CoinModel coin, int value, BATTLE_EVENT_TIMING timing, bool isCritical) { }
    public virtual void OnStartEnemyAttack(BattleUnitModel unit, BattleActionModel opponentAction, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnEndEnemyAttack(BattleActionModel action, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBeforeDefense(BattleActionModel action) { }
    public virtual void OnRoundEnd(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRoundEnd_Disappeared(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRetreat(BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd_After() { }
    public virtual void Refresh_OnRoundEndAfter() { }
    public void UpdateActiveConditionWithoutEffect() { }
    public virtual void OnStageEnd() { }
    public virtual void RightBeforeGiveBuffBySkill(SkillModel skill, CoinModel coinOrNull, BUFF_UNIQUE_KEYWORD buf, int stack, int turn, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
    public virtual void RightAfterGiveBuffBySkill(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD buf, int originalStack, int originalTurn, int resultStack, int resultTurn, int activeRound, BattleUnitModel target, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { }
    public virtual void RightAfterTakeBuffBySkill(BattleUnitModel unit, BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, BattleUnitModel giver, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical, int afterAdderStack, int afterAdderTurn) { }
    public virtual void RightBeforeOtherUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
    public virtual void RightAfterOtherUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
    public virtual void RightAfterAnyUnitGetAnyBuff(BattleUnitModel receiver, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, int activeRound, BattleUnitModel giverOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, int overStack, int overTurn) { }
    public virtual void RightAfterLosingBuff(int loseStack, int loseTurn, BuffInfo loseBuffInfo, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnSucceedToGiveSwitchToSpecialVibration(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int prevStack, int prevTurn, int afterStack, int afterTurn, bool isPileUp, BATTLE_EVENT_TIMING timing, ABILITY_SOURCE_TYPE abilitySourceType) { }
    public virtual void RightAfterGetAnyBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, int overStack, int overTurn) { }
    public virtual void RightAfterGetAnyBuffAtPart(BattleUnitModel_Abnormality_Part part, BUFF_UNIQUE_KEYWORD keyword, int stack, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull) { }
    public virtual void RightAfterDestroyAnyBuffAtPart(BattleUnitModel_Abnormality_Part part, BuffInfo destroyedBuffInfo, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDestroy(BattleUnitModel destroyerOrNull, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnOtherPartDestroyed(BattleUnitModel_Abnormality_Part destroyedPart) { }
    public virtual void OnPartDestroyed(BattleUnitModel_Abnormality_Part destroyedPart, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnPartBreaked(BattleUnitModel_Abnormality_Part breakedPart, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnPartRecoverBreak(BattleUnitModel_Abnormality_Part recoveredPart, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRegenerate(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnPartRegenerate(BattleUnitModel_Abnormality_Part part, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnZeroHp() { }
    public virtual void OnDie(BattleUnitModel killer, BattleActionModel actionOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBreak(BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isBreakForcely) { }
    public virtual void OnEnemyBrokenByAttacker(BattleActionModel actionOrNull, BattleUnitModel target, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDieOtherUnit(BattleUnitModel killer, BattleUnitModel dead, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnDieOtherUnit_Retreated(BattleUnitModel killer, BattleUnitModel dead, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnDieOtherUnit_Disappeared(BattleUnitModel killer, BattleUnitModel dead, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnRetreatOtherUnit(BattleUnitModel retreatUnit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnRetreatOtherUnit_Retreated(BattleUnitModel retreatUnit, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBreakOtherUnit(BattleUnitModel breakedUnit, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDiscardSinOtherUnit(BattleUnitModel discardUnit, UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
    public virtual void OnDiscardSin(UnitSinModel sin, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnDisappeared(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnReturnFromDisappeared(BATTLE_EVENT_TIMING timing) { }
    public virtual void OnVibrationExplosion(BattleUnitModel explodedUnit, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE abilitySrc, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnVibrationExplosionOtherUnit(BattleUnitModel explodedUnit, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, ABILITY_SOURCE_TYPE abilitySrc, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnTakeAttackDamageOtherUnit(BattleActionModel action, int realDmg, int hpDmg, BattleUnitModel attackedUnit, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnUseBuffStackBySkill(BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, int stack, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnUseBloodDinnerUnit(BattleUnitModel usedUnit, int stack, BATTLE_EVENT_TIMING timing) { }
    public virtual bool IsTargetable(BattleUnitModel attacker) { return default; }
    public virtual bool IsTargetableParts(BattleUnitModel attacker) { return default; }
    public virtual bool CanBeChangedTarget(BattleActionModel action) { return default; }
    public virtual bool CanGiveConcentratedAttack(BattleActionModel action) { return default; }
    public virtual bool CanTakeSupportiveDefense(BattleUnitModel supportiveDefender, BattleActionModel attackerActionOrNull) { return default; }
    public virtual bool IsRegeneratable() { return default; }
    public virtual bool SpreadHpDmgToAbnormality(int value, BattleUnitModel attackerOrNull, BattleActionModel attackerActionOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual bool SpreadHpDmgFromPart(AB_PART_TYPE partType, int value, BattleUnitModel attackOrNull, BattleActionModel attackerActionOrNull, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual bool CheckImmortal(BATTLE_EVENT_TIMING timing, int newHp, bool isInstantDeath, BUFF_UNIQUE_KEYWORD buff, BattleActionModel actionOrNull = null) { return default; }
    public virtual bool IsAbnormalityImmortal(BATTLE_EVENT_TIMING timing, int newHp, bool isInstantDeath, BUFF_UNIQUE_KEYWORD buff, BattleActionModel actionOrNull = null) { return default; }
    public virtual bool CheckImmortalOtherUnit(BattleUnitModel checkTarget, int newHp, bool isInstantDeath, BUFF_UNIQUE_KEYWORD buff) { return default; }
    public virtual void OnGiveImmortalState(BattleUnitModel immortalTaker, BATTLE_EVENT_TIMING timing) { }
    public virtual int GetInitBuffMaxStackAdder(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual int GetInitBuffMaxTurnAdder(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual int GetTakeBuffTurnAdderOtherUnit(BattleUnitModel taker, BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, int originalTurn, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int GetGiveBuffTurnAdder(BattleActionModel action, SkillModel skill, CoinModel coinOrNull, BattleUnitModel target, BUFF_UNIQUE_KEYWORD buf, int currentStack, int currentTurn, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int GetTakeBuffStackAdder(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD buf, int originStack, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int GetTakeBuffTurnAdder(BattleActionModel action, SkillModel skill, BUFF_UNIQUE_KEYWORD buf, int originalTurn, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int GetAggroAdder(SinActionModel sinaction) { return default; }
    public virtual int GetAttackWeightAdder(BattleActionModel action) { return default; }
    public virtual int GetMentalSystemResultIncreaseAdder() { return default; }
    public virtual int GetMentalSystemResultDecreaseAdder() { return default; }
    public virtual int GetGiveBuffStackAdder(BattleActionModel action, SkillModel skill, CoinModel coinOrNull, BattleUnitModel target, BUFF_UNIQUE_KEYWORD buf, int currentStack, int currentTurn, int activeRound, BATTLE_EVENT_TIMING timing, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public virtual int GetUseBuffTurnAdder(BattleActionModel action, SkillModel skill, int turn, BUFF_UNIQUE_KEYWORD buf) { return default; }
    public virtual float GetTakeBuffStackMultiplier(SkillModel skill, BUFF_UNIQUE_KEYWORD buf) { return default; }
    public virtual float GetTakeBuffTurnMultiplier(SkillModel skill, BUFF_UNIQUE_KEYWORD buf) { return default; }
    public virtual int GetSinBuffDamageAdder(BUFF_UNIQUE_KEYWORD buff, int dmg) { return default; }
    public virtual float GetSinBuffDamageMultiplier(BUFF_UNIQUE_KEYWORD buff) { return default; }
    public virtual void OnActivateSinBuffEffect(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int takeDmg, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isForced, Il2CppSystem.Nullable<bool> isCritical) { }
    public virtual void OnActivateOtherUnitSinBuffEffect(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword, BattleUnitModel buffOwner, int takeDmg, BattleActionModel actionOrNull, BATTLE_EVENT_TIMING timing, bool isForced) { }
    public virtual bool IgnoreSinBuffHpDamage(BUFF_UNIQUE_KEYWORD keyword, int dmg, bool isForeced, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual void OnIgnoreSinBuffHpDamage(BUFF_UNIQUE_KEYWORD keyword, int dmg, bool isForeced, BATTLE_EVENT_TIMING timing) { }
    public virtual int GetMaxBuffStackAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual int GetMaxBuffTurnAdder(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual float GetTakeHpHealMultiplier(BattleUnitModel healerOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
    public virtual float GetTakeHpHealMultiplierPart(BattleUnitModel_Abnormality_Part part, BattleUnitModel healerOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
    public virtual int GetTakeHpHealAdder(BattleUnitModel healerOrNull, ABILITY_SOURCE_TYPE srcType) { return default; }
    public virtual float GetGiveBsGaugeUpMultiplier(bool onGiveExplosion, BattleActionModel actionOrNull, CoinModel coinOrNull) { return default; }
    public virtual float GetBsGaugeUpMultiplier(bool onGiveExplosion, BattleActionModel actionOrNull, CoinModel coinOrNull) { return default; }
    public virtual int GetSkillPoolCountAdder(int index, UnitAttribute attribute) { return default; }
    public virtual bool CanTeamKill(BattleActionModel action) { return default; }
    public virtual bool IsActionable() { return default; }
    public virtual bool ChangeResistOnBreak() { return default; }
    public virtual bool ChangeResistOnBreak_Part(BattleUnitModel_Abnormality_Part part) { return default; }
    public virtual bool CanPickSkill() { return default; }
    public virtual bool IgnoreCheckBreak(DAMAGE_SOURCE_TYPE dmgSrcType, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual bool IgnoreBreak() { return default; }
    public virtual bool IgnoreBreakExceptForcedCase() { return default; }
    public virtual bool IgnorePanic() { return default; }
    public virtual bool CanOverwritePanicType() { return default; }
    public virtual bool IsOverwriteTargetList() { return default; }
    public virtual void OverwriteTargetableList(List<SinActionModel> targetableSlotListOrNull, List<BattleUnitModel> originalTargetListOrNull) { }
    public virtual List<PrimeTargetData> GetPrimeTargets(BattleActionModel action) { return default; }
    public virtual void OnStartPhase(PHASE phase, BATTLE_EVENT_TIMING timing) { }
    public virtual bool HasFakeDead() { return default; }
    public virtual bool CanCreateEmptySlot() { return default; }
    public virtual bool CanCreateEmptySlotPart(BattleUnitModel_Abnormality_Part part) { return default; }
    public virtual int GetActionSlotAdder() { return default; }
    public virtual int GetMaxHpAdder() { return default; }
    public virtual float GetMaxHpMultiplier() { return default; }
    public virtual float GetMaxHpMultiplierPartToAbnormality() { return default; }
    public virtual int GetMaxHpAdderPart(BattleUnitModel_Abnormality_Part part) { return default; }
    public virtual bool CanTakeMpHeal(BattleUnitModel healerOrNull, int mp, ABILITY_SOURCE_TYPE srcType) { return default; }
    public virtual void OnAfterTryTakeHpHeal(BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnBeforeTryTakeMpHeal(BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnAfterTryTakeMpHeal(BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
    public virtual int GetSpeedAdder() { return default; }
    public virtual int GetMaxSpeedAdder() { return default; }
    public virtual int GetMinSpeedAdder() { return default; }
    public virtual bool UseOnlyDefaultMinSpeed() { return default; }
    public virtual bool UseOnlyDefaultMaxSpeed() { return default; }
    public virtual void CheckLoseBuffStackAndTurn(BuffInfo info, ref int loseStack, ref int loseTurn, BATTLE_EVENT_TIMING timing) { }
    public virtual bool CheckUnitGivingBuffCategory(BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public virtual bool CheckUnitGivingBuffKeyword(BUFF_UNIQUE_KEYWORD keyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public virtual bool CheckSkillGivingBuffCategory(BattleActionModel action, BUFF_CATEGORY_KEYWORD category, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public virtual bool CheckSkillGivingBuff(BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, GIVING_BUFF_SKILL_TARGET_TYPE targetType, out bool stackGiver, out bool turnGiver) { stackGiver = default; turnGiver = default; return default; }
    public virtual int GetCoinScaleAdder(BattleActionModel action, BattleActionModel oppoActionOrNull, CoinModel coin) { return default; }
    public virtual int GetExpectedCoinScaleAdder(BattleActionModel action, CoinModel coin, SinActionModel expectedTargetSinActionOrNull) { return default; }
    public virtual int GetParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult, int parryingCount) { return default; }
    public virtual int GetExpectedParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoActionOrNull, int oppoResult) { return default; }
    public virtual int GetOpponentParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public virtual int GetExpectedOpponentParryingResultAdder(BattleActionModel action, int actorResult, BattleActionModel oppoAction, int oppoResult) { return default; }
    public virtual int GetSkillPowerAdder(BattleActionModel action, COIN_ROLL_TYPE rollType) { return default; }
    public virtual int GetExpectedSkillPowerAdder(BattleActionModel action, List<BattleActionModel> prevActions, COIN_ROLL_TYPE rollType, SinActionModel expectedTargetSinActionOrNull) { return default; }
    public virtual int GetSkillPowerResultAdder(BattleActionModel action, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int GetExpectedSkillPowerResultAdder(BattleActionModel action, List<BattleActionModel> prevActions, BattleUnitModel expectedTarget) { return default; }
    public virtual float GetAtkResistAdder(ATK_BEHAVIOUR type) { return default; }
    public virtual float GetAtkResistMultiplier(ATK_BEHAVIOUR type) { return default; }
    public virtual Il2CppSystem.Nullable<float> OverwriteAtkDefaultResist(ATK_BEHAVIOUR type) { return default; }
    public virtual Il2CppSystem.Nullable<float> OverwriteAtkResist(ATK_BEHAVIOUR type) { return default; }
    public virtual int GetAttackAdder(BattleActionModel actionOrNull) { return default; }
    public virtual float GetDefenseMultiplier() { return default; }
    public virtual int GetUnitDefaultLevelAdder() { return default; }
    public virtual int GetDefenseAdder() { return default; }
    public virtual int GetUnitDefenseAdder() { return default; }
    public virtual float GetAttributeResistAdder(ATTRIBUTE_TYPE type) { return default; }
    public virtual float GetAttributeResistMultiplier(ATTRIBUTE_TYPE type) { return default; }
    public virtual Il2CppSystem.Nullable<float> OverwriteAttributeDefaultResist(ATTRIBUTE_TYPE type) { return default; }
    public virtual Il2CppSystem.Nullable<float> OverwriteAttributeResist(ATTRIBUTE_TYPE type) { return default; }
    public virtual Il2CppSystem.Nullable<int> OverwriteMaxBuffStack(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual Il2CppSystem.Nullable<int> OverwriteMaxBuffTurn(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual Il2CppSystem.Nullable<int> OverwriteSkillID(int originID) { return default; }
    public virtual Il2CppSystem.Nullable<int> OverwriteSpeed(int speed) { return default; }
    public virtual bool CanChangeMainTargetRegardlessSpeed(BattleUnitModel unit, BattleActionModel selfAction, BattleActionModel oppoAction) { return default; }
    public virtual float GetAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel target, bool isWinDuel, bool isCritical) { return default; }
    public virtual float GetExpectedAttackDmgMultiplier(BattleActionModel action, CoinModel coin, BattleUnitModel targetOrNull, SinActionModel targetSinActionOrNull) { return default; }
    public virtual float GetTakeAttackDmgMultiplier(BattleActionModel action, BattleUnitModel attacker, bool isCritical) { return default; }
    public virtual float GetExpectedTakeAttackDmgMultiplier(BattleActionModel action, BattleUnitModel attacker) { return default; }
    public virtual int GetAttackDmgAdder(BattleActionModel action, BattleUnitModel target) { return default; }
    public virtual int GetExpectedAttackDmgAdder(BattleActionModel action, BattleUnitModel targetOrNull) { return default; }
    public virtual int GetTakeAttackDmgAdder(BattleActionModel action, BattleUnitModel attacker) { return default; }
    public virtual int GetAttackHpDmgAdder(BattleUnitModel target) { return default; }
    public virtual int GetExpectedAttackHpDmgAdder(BattleUnitModel target) { return default; }
    public virtual int GetTakeHpDmgAdder() { return default; }
    public virtual int GetExpectedTakeHpDmgAdder() { return default; }
    public virtual int ChangeAttackDamage(BattleActionModel action, BattleUnitModel target, CoinModel coin, int resultDmg, ref bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool IsChangeAttackDamage(BattleActionModel action, BattleUnitModel target, CoinModel coin, int resultDmg, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual int ChangeTakeDamage(BattleActionModel action, CoinModel coinOrNull, int resultDmg, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing, int preCalculatedDmg) { return default; }
    public virtual bool IsChangeTakeDamage(BattleActionModel action, CoinModel coinOrNull, int resultDmg, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual int ChangeMpDamage(int resultDmg, BattleActionModel actionOrNull, BASE_MENTAL_CONDITION mentalConditionOrNone, BUFF_UNIQUE_KEYWORD keywordOrNone, AbilityBase abilityOrNull, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool IsChangeMpDamage(int resultDmg, BattleActionModel actionOrNull, BASE_MENTAL_CONDITION mentalConditionOrNone, BUFF_UNIQUE_KEYWORD keywordOrNone, AbilityBase abilityOrNull) { return default; }
    public virtual float GetHpHealMultiplier(BattleUnitModel target) { return default; }
    public virtual float GetCriticalChanceAdder(Dictionary<BUFF_UNIQUE_KEYWORD, float> affectKeywords) { return default; }
    public virtual float GetCriticalDamageRatioResultMultiplier(BattleActionModel action) { return default; }
    public virtual void OnTakeHpDamage(int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnTakeHpDamagePart(BattleUnitModel_Abnormality_Part part, int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnTakeHpDamageOtherUnit(BattleUnitModel damaged, int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, List<BattleUnitModel> relatedUnitsOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnTryTakeHpDamage(int finalDamage, int hpDamage, BattleActionModel actionOrNull, BattleUnitModel attackerOrNull, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnTakeAttackConfirmed(BattleActionModel action, CoinModel coin, BattleUnitModel attacker, BATTLE_EVENT_TIMING timing) { }
    public virtual Il2CppSystem.Nullable<float> OverwriteAtkResistWhenDestroyed(ATK_BEHAVIOUR type) { return default; }
    public virtual void OnChangeHp(int oldHp, int newHp, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel attackerOrNull, BattleActionModel actionOrNull, BUFF_UNIQUE_KEYWORD keyword) { }
    public virtual void OnChangeMp(int oldMp, int newMp) { }
    public virtual void OnChangeMpOther(BattleUnitModel mpChangeUnit, int oldMp, int newMp) { }
    public virtual void OnTakeMpDamage(BattleUnitModel attacker, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleActionModel actionOrNull) { }
    public virtual void OnTakeMpDamageOther(BattleUnitModel mpDmgUnit, BattleUnitModel attackerOrNull, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BUFF_UNIQUE_KEYWORD buffKeyword, BattleActionModel actionOrNull) { }
    public virtual void OnAfterTryTakeMpHealOther(BattleUnitModel mpHealUnit, BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnUseBuffTurnBySkill(SkillModel skill, BUFF_UNIQUE_KEYWORD bufKeyword, int turn, BATTLE_EVENT_TIMING timing) { }
    public virtual void OnUseBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public virtual void BeforeUseBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public virtual float GetCoinProbAdder() { return default; }
    public virtual bool OverwriteCoinProb(BattleUnitModel unit, SkillModel skill, out float prob) { prob = default; return default; }
    public virtual void OnPickSkills() { }
    public virtual void OnAddActionToPart(BattleUnitModel_Abnormality_Part part, BattleActionModel action) { }
    public virtual void OnAddCoinByAbility(BattleActionModel action, CoinModel newCoin, BATTLE_EVENT_TIMING timing) { }
    public virtual void RightAfterDestroyAnyBuff(BuffInfo destroyedBuffInfo, BATTLE_EVENT_TIMING timing) { }
    public virtual bool CheckIfTurnToCorpesOnDie() { return default; }
    public virtual void OnCanceledByLackOfBuffsAtStartCoin(BattleActionModel action, CoinModel coin, List<BUFF_UNIQUE_KEYWORD> lackOfBuffs, BATTLE_EVENT_TIMING timing) { }
    public virtual void CheckOverwriteGettingBuff(ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, ref BUFF_UNIQUE_KEYWORD keyword, ref int stack, ref int turn, ref int activeRound) { }
    public virtual bool IsAllowedToGiveBuff(BUFF_UNIQUE_KEYWORD keyword) { return default; }
    public virtual bool BlockGivingBuff(BattleActionModel action, BattleUnitModel buffTarget, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<int> activeRound, CoinModel coinOrNull, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public virtual void OnFailedToGetBuff(BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel giverActionOrNull) { }
    public virtual void RightAfterFailingGetAnyBuff(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, BattleUnitModel giverOrNull, BattleActionModel actionOrNull, int overStack, int overTurn) { }
    public virtual void OnFailedToGiveBuff(BattleUnitModel target, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, int activeRound, ABILITY_SOURCE_TYPE abilitySrcType, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
    public virtual void OnUseCoinConsume(BattleUnitModel owner, BattleActionModel action, CoinModel coin, BUFF_UNIQUE_KEYWORD keyword, int stack, int turn, BATTLE_EVENT_TIMING timing) { }
    public virtual Il2CppSystem.Nullable<int> OverwritePartSpeed(int speed, BattleUnitModel_Abnormality_Part part) { return default; }
    public virtual bool IsBlockingSinkingBuffEffectReact(int stack, int turn, BattleActionModel attackerAction, CoinModel attackerCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool IsBlockingTargetSinkingBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual Il2CppSystem.Nullable<bool> OverwriteCanDuel(BattleActionModel selfAction, BattleActionModel opponentAction) { return default; }
    public virtual bool IsBlockingBurstBuffEffectReact(int stack, int turn, BattleActionModel attackerActionOrNull, CoinModel attackerCoinOrNull, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool IsBlockingTargetBurstBuffEffectReact(BattleUnitModel target, int stack, int turn, BattleActionModel selfAction, CoinModel selfCoin, bool isCritical, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool BlockLoseBuffByReactWithAction(BattleUnitModel unit, BattleUnitModel target, BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, Il2CppSystem.Nullable<bool> isCritical) { return default; }
    public virtual bool BlockLoseBuffStack(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool BlockLoseBuffTurn(BattleUnitModel unit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { return default; }
    public virtual bool ModifyMpChangeValue(int oldMp, int newMp, out int changedNewMp) { changedNewMp = default; return default; }
    public virtual void OnAddBattleAction(SinActionModel actorAction, SinActionModel targetActionNullable) { }
    public virtual void OnRemoveBattleAction(SinActionModel actorAction) { }
    public virtual bool IsRunUniqueAction(UniqueCutInTiming uniqueTiming, BattleActionModel thisAction, BattleActionModel mainAction, BattleActionModel oppoActionOrNull) { return default; }
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Battle;
using BattleUI.BattleUnit;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using LimbusCompany.BattleLibrary.StartData;
using Logger.Battle;
using SD;
using Server;
using UnityEngine;
using Utils;

public class BattleObjectManager : SingletonBehavior<BattleObjectManager>
{
    // Nested Classes
    public class PlayerInfo : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr__playerData;
        private static readonly System.IntPtr NativeFieldInfoPtr__intstanceID;
        private static readonly System.IntPtr NativeFieldInfoPtr__slotCount;
        private static readonly System.IntPtr NativeFieldInfoPtr__isValid;
        private static readonly System.IntPtr NativeFieldInfoPtr__isDead;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_PlayerData_Public_get_PlayerUnitData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_CharacterId_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_InstanceID_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_SlotCount_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_Level_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_SyncLevel_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_IsDead_Public_get_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlayerUnitData_Int32_Int32_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_SetInvalid_Public_Void_0;

        public PlayerUnitData _playerData { get { return default; } set { } }
        public int _intstanceID { get { return default; } set { } }
        public int _slotCount { get { return default; } set { } }
        public bool _isValid { get { return default; } set { } }
        public bool _isDead { get { return default; } set { } }
        public PlayerUnitData PlayerData { get { return default; } }
        public int CharacterId { get { return default; } }
        public int InstanceID { get { return default; } }
        public int SlotCount { get { return default; } }
        public int Level { get { return default; } }
        public int SyncLevel { get { return default; } }
        public bool IsValid { get { return default; } }
        public bool IsDead { get { return default; } }

        static PlayerInfo() { }
        public PlayerInfo(PlayerUnitData data, int instanceID, int slotCount, bool isDead) : base(default(System.IntPtr)) { }
        public void SetInvalid() { }
        public PlayerInfo(System.IntPtr pointer) : base(pointer) { }
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct EnemyInfo
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unitID;
        private static readonly System.IntPtr NativeFieldInfoPtr_characterID;
        private static readonly System.IntPtr NativeFieldInfoPtr_unitLevel;
        private static readonly System.IntPtr NativeFieldInfoPtr_unitSyncLevel;
        private static readonly System.IntPtr NativeFieldInfoPtr_instanceID;
        private static readonly System.IntPtr NativeFieldInfoPtr_isDead;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_Boolean_0;

        [FieldOffset(0)] public int unitID;
        [FieldOffset(4)] public int characterID;
        [FieldOffset(8)] public int unitLevel;
        [FieldOffset(12)] public int unitSyncLevel;
        [FieldOffset(16)] public int instanceID;
        [FieldOffset(20)][MarshalAs(UnmanagedType.U1)] public bool isDead;

        static EnemyInfo() { }
        public EnemyInfo(int unitID, int characterID, int unitLevel, int unitSyncLevel, int instanceID, bool isDead) { }
        public Il2CppSystem.Object BoxIl2CppObject() { return default; }
    }

    public class RetreatData : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr__retreatUnit;
        private static readonly System.IntPtr NativeFieldInfoPtr__canReturnToField;
        private static readonly System.IntPtr NativeFieldInfoPtr__returnType;
        private static readonly System.IntPtr NativeFieldInfoPtr__priority;
        private static readonly System.IntPtr NativeFieldInfoPtr__triggerUnit;
        private static readonly System.IntPtr NativeFieldInfoPtr__retreatKeyword;
        private static readonly System.IntPtr NativeFieldInfoPtr__retreatTurn;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_Faction_Public_get_UNIT_FACTION_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_InstanceID_Public_get_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_ReturnType_Public_get_RETURN_TYPE_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_Priority_Public_get_PRIORITY_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_TriggerUnit_Public_get_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_RetreatKeyword_Public_get_BUFF_UNIQUE_KEYWORD_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BattleUnitModel_RETURN_TYPE_BattleUnitModel_BUFF_UNIQUE_KEYWORD_PRIORITY_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_UNIT_FACTION_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_After_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_ChangeReturnableState_Public_Void_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_ReturnToField_Public_Void_Int32_BattleUnitModel_BUFF_UNIQUE_KEYWORD_List_1_OnReleaseStandByOrOnReturnData_BATTLE_EVENT_TIMING_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_CanReturnToField_Public_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsExit_Public_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsForcedToExit_Public_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsReturnableState_Public_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_IsRemoveTargetData_Public_Boolean_0;

        public BattleUnitModel _retreatUnit { get { return default; } set { } }
        public bool _canReturnToField { get { return default; } set { } }
        public RetreatReservationData.RETURN_TYPE _returnType { get { return default; } set { } }
        public RetreatReservationData.PRIORITY _priority { get { return default; } set { } }
        public BattleUnitModel _triggerUnit { get { return default; } set { } }
        public BUFF_UNIQUE_KEYWORD _retreatKeyword { get { return default; } set { } }
        public int _retreatTurn { get { return default; } set { } }
        public UNIT_FACTION Faction { get { return default; } }
        public int InstanceID { get { return default; } }
        public RetreatReservationData.RETURN_TYPE ReturnType { get { return default; } }
        public RetreatReservationData.PRIORITY Priority { get { return default; } }
        public BattleUnitModel TriggerUnit { get { return default; } }
        public BUFF_UNIQUE_KEYWORD RetreatKeyword { get { return default; } }

        static RetreatData() { }
        public RetreatData(BattleUnitModel retreatUnit, RetreatReservationData.RETURN_TYPE returnType, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, RetreatReservationData.PRIORITY priority) : base(default(System.IntPtr)) { }
        public bool IsMatch(BattleUnitModel unit) { return default; }
        public bool IsMatch(UNIT_FACTION faction) { return default; }
        public bool IsMatch(int characterID) { return default; }
        public void OnRoundEnd_After() { }
        public void ChangeReturnableState(bool canReturnToField) { }
        public void ReturnToField(int copyTargetSlotCount, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, List<OnReleaseStandByOrOnReturnData> batonPassTargetAbilities, BATTLE_EVENT_TIMING timing) { }
        public bool CanReturnToField() { return default; }
        public bool IsExit() { return default; }
        public bool IsForcedToExit() { return default; }
        public bool IsReturnableState() { return default; }
        public bool IsRemoveTargetData() { return default; }
        public RetreatData(System.IntPtr pointer) : base(pointer) { }
    }

    public class BattleUnit : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr__model;
        private static readonly System.IntPtr NativeFieldInfoPtr__view;
        private static readonly System.IntPtr NativeFieldInfoPtr__position;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BattleUnitModel_BattleUnitView_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_View_Public_get_BattleUnitView_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_Model_Public_get_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_SetFormationPosition_Public_Void_Vector3_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_DisableView_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_DestroyView_Public_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_GetModelLog_Public_BattlerModelLog_0;

        public BattleUnitModel _model { get { return default; } set { } }
        public BattleUnitView _view { get { return default; } set { } }
        public Vector3 _position { get { return default; } set { } }
        public BattleUnitView View { get { return default; } }
        public BattleUnitModel Model { get { return default; } }
        public Vector3 Position { get { return default; } }

        static BattleUnit() { }
        public BattleUnit(BattleUnitModel model, BattleUnitView view) : base(default(System.IntPtr)) { }
        public virtual void RandomizeCryptoKey() { }
        public void SetFormationPosition(Vector3 pos) { }
        public void DisableView() { }
        public bool DestroyView() { return default; }
        public BattlerModelLog GetModelLog() { return default; }
        public BattleUnit(System.IntPtr pointer) : base(pointer) { }
    }

    [System.Serializable]
    public sealed class __c : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___9;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_2;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_3;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_4;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_5;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_6;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_7;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_8;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_9;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_10;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_11;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_12;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_13;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__61_15;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__70_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__117_2;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__117_3;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__117_4;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__147_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__177_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__180_4;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__180_5;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__180_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__199_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__203_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__203_1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__210_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__210_1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__210_2;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__210_3;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__211_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__217_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__217_1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__217_2;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__217_3;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__234_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__236_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__237_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__238_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__238_1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__240_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__241_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__242_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__243_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__251_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__255_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__287_0;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__287_1;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_0_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_1_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_2_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_3_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_4_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_5_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_6_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_7_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_8_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_9_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_10_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_11_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_12_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_13_Internal_Boolean_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__61_15_Internal_Int32_EnemyDataByStage_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CreateAllyUnits_b__70_0_Internal_Int32_PlayerUnitData_PlayerUnitData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundEnd_ChecKRetreat_b__117_2_Internal_Boolean_RetreatData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundEnd_ChecKRetreat_b__117_3_Internal_Boolean_RetreatData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundEnd_ChecKRetreat_b__117_4_Internal_Boolean_RetreatData_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetModelList_b__147_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetRandomAliveViewWithActionable_b__177_0_Internal_Boolean_BattleUnitView_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__180_4_Internal_Boolean_SinActionModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__180_5_Internal_Boolean_SinActionModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__180_0_Internal_Boolean_BUFF_UNIQUE_KEYWORD_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Prepare_b__199_0_Internal_Boolean_PlayerInfo_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__SwapSpeedBetweenAllies_b__203_0_Internal_Int32_BattleUnitModel_Player_BattleUnitModel_Player_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__SwapSpeedBetweenAllies_b__203_1_Internal_Int32_Int32_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Enemy_Pick_Skills_b__210_0_Internal_Boolean_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Enemy_Pick_Skills_b__210_1_Internal_Int32_BattleUnit_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Enemy_Pick_Skills_b__210_2_Internal_Boolean_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Enemy_Pick_Skills_b__210_3_Internal_Boolean_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_Assistant_Pick_Skills_b__211_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_View_After_b__217_0_Internal_Int32_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_View_After_b__217_1_Internal_Int32_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_View_After_b__217_2_Internal_Int32_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStart_View_After_b__217_3_Internal_Int32_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveList_b__234_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitIncludeFakeDead_b__236_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitIncludeDisappeared_b__237_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitIncludeDisappearedOrFakeDead_b__238_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitIncludeDisappearedOrFakeDead_b__238_1_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveList_b__240_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveListExceptAbnormalitySelf_b__241_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveListExceptAbnormalityPart_b__242_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveEnemyExceptAbnormalityPart_b__243_0_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetRandomAliveAliyCharacterWithNoWeridStatus_b__251_0_Internal_Boolean_BattleUnitView_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ArrangeTeamPosition_b__255_0_Internal_Int32_BattleUnit_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSpeedRatio_b__287_0_Internal_Int32_Int32_BattleUnit_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSpeedRatio_b__287_1_Internal_Int32_Int32_BattleUnit_0;

        public static __c __9 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_1 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_2 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_3 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_4 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_5 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_6 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_7 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_8 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_9 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_10 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_11 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_12 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<int> __9__61_13 { get { return default; } set { } }
        public static Il2CppSystem.Converter<EnemyDataByStage, int> __9__61_15 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<PlayerUnitData> __9__70_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<RetreatData> __9__117_2 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<RetreatData> __9__117_3 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<RetreatData> __9__117_4 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__147_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitView> __9__177_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<SinActionModel> __9__180_4 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<SinActionModel> __9__180_5 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BUFF_UNIQUE_KEYWORD> __9__180_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<PlayerInfo> __9__199_0 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<BattleUnitModel_Player> __9__203_0 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<int> __9__203_1 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnit> __9__210_0 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<BattleUnit> __9__210_1 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnit> __9__210_2 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnit> __9__210_3 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__211_0 { get { return default; } set { } }
        public static Il2CppSystem.Func<BattleUnitModel, int> __9__217_0 { get { return default; } set { } }
        public static Il2CppSystem.Func<BattleUnitModel, int> __9__217_1 { get { return default; } set { } }
        public static Il2CppSystem.Func<BattleUnitModel, int> __9__217_2 { get { return default; } set { } }
        public static Il2CppSystem.Func<BattleUnitModel, int> __9__217_3 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__234_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__236_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__237_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__238_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__238_1 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__240_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__241_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__242_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitModel> __9__243_0 { get { return default; } set { } }
        public static Il2CppSystem.Predicate<BattleUnitView> __9__251_0 { get { return default; } set { } }
        public static Il2CppSystem.Comparison<BattleUnit> __9__255_0 { get { return default; } set { } }
        public static Il2CppSystem.Func<int, BattleUnit, int> __9__287_0 { get { return default; } set { } }
        public static Il2CppSystem.Func<int, BattleUnit, int> __9__287_1 { get { return default; } set { } }

        static __c() { }
        public __c() : base(default(System.IntPtr)) { }
        public bool _Init_b__61_0(int x) { return default; }
        public bool _Init_b__61_1(int x) { return default; }
        public bool _Init_b__61_2(int x) { return default; }
        public bool _Init_b__61_3(int x) { return default; }
        public bool _Init_b__61_4(int x) { return default; }
        public bool _Init_b__61_5(int x) { return default; }
        public bool _Init_b__61_6(int x) { return default; }
        public bool _Init_b__61_7(int x) { return default; }
        public bool _Init_b__61_8(int x) { return default; }
        public bool _Init_b__61_9(int x) { return default; }
        public bool _Init_b__61_10(int x) { return default; }
        public bool _Init_b__61_11(int x) { return default; }
        public bool _Init_b__61_12(int x) { return default; }
        public bool _Init_b__61_13(int x) { return default; }
        public int _Init_b__61_15(EnemyDataByStage x) { return default; }
        public int _CreateAllyUnits_b__70_0(PlayerUnitData x, PlayerUnitData y) { return default; }
        public bool _OnRoundEnd_ChecKRetreat_b__117_2(RetreatData x) { return default; }
        public bool _OnRoundEnd_ChecKRetreat_b__117_3(RetreatData x) { return default; }
        public bool _OnRoundEnd_ChecKRetreat_b__117_4(RetreatData x) { return default; }
        public bool _GetModelList_b__147_0(BattleUnitModel x) { return default; }
        public bool _GetRandomAliveViewWithActionable_b__177_0(BattleUnitView x) { return default; }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__180_4(SinActionModel x) { return default; }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__180_5(SinActionModel x) { return default; }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__180_0(BUFF_UNIQUE_KEYWORD x) { return default; }
        public bool _OnRoundStart_Prepare_b__199_0(PlayerInfo x) { return default; }
        public int _SwapSpeedBetweenAllies_b__203_0(BattleUnitModel_Player x, BattleUnitModel_Player y) { return default; }
        public int _SwapSpeedBetweenAllies_b__203_1(int x, int y) { return default; }
        public bool _OnRoundStart_Enemy_Pick_Skills_b__210_0(BattleUnit x) { return default; }
        public int _OnRoundStart_Enemy_Pick_Skills_b__210_1(BattleUnit x, BattleUnit y) { return default; }
        public bool _OnRoundStart_Enemy_Pick_Skills_b__210_2(BattleUnit x) { return default; }
        public bool _OnRoundStart_Enemy_Pick_Skills_b__210_3(BattleUnit x) { return default; }
        public bool _OnRoundStart_Assistant_Pick_Skills_b__211_0(BattleUnitModel x) { return default; }
        public int _OnRoundStart_View_After_b__217_0(BattleUnitModel x) { return default; }
        public int _OnRoundStart_View_After_b__217_1(BattleUnitModel x) { return default; }
        public int _OnRoundStart_View_After_b__217_2(BattleUnitModel x) { return default; }
        public int _OnRoundStart_View_After_b__217_3(BattleUnitModel x) { return default; }
        public bool _GetAliveList_b__234_0(BattleUnitModel x) { return default; }
        public bool _GetAliveUnitIncludeFakeDead_b__236_0(BattleUnitModel x) { return default; }
        public bool _GetAliveUnitIncludeDisappeared_b__237_0(BattleUnitModel x) { return default; }
        public bool _GetAliveUnitIncludeDisappearedOrFakeDead_b__238_0(BattleUnitModel x) { return default; }
        public bool _GetAliveUnitIncludeDisappearedOrFakeDead_b__238_1(BattleUnitModel x) { return default; }
        public bool _GetAliveList_b__240_0(BattleUnitModel x) { return default; }
        public bool _GetAliveListExceptAbnormalitySelf_b__241_0(BattleUnitModel x) { return default; }
        public bool _GetAliveListExceptAbnormalityPart_b__242_0(BattleUnitModel x) { return default; }
        public bool _GetAliveEnemyExceptAbnormalityPart_b__243_0(BattleUnitModel x) { return default; }
        public bool _GetRandomAliveAliyCharacterWithNoWeridStatus_b__251_0(BattleUnitView x) { return default; }
        public int _ArrangeTeamPosition_b__255_0(BattleUnit x, BattleUnit y) { return default; }
        public int _GetSpeedRatio_b__287_0(int _, BattleUnit value) { return default; }
        public int _GetSpeedRatio_b__287_1(int _, BattleUnit value) { return default; }
        public __c(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass117_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unit;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundEnd_ChecKRetreat_b__0_Internal_Boolean_SupportUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundEnd_ChecKRetreat_b__1_Internal_Boolean_SupportUnitModel_0;

        public BattleUnitModel unit { get { return default; } set { } }

        static __c__DisplayClass117_0() { }
        public __c__DisplayClass117_0() : base(default(System.IntPtr)) { }
        public bool _OnRoundEnd_ChecKRetreat_b__0(SupportUnitModel s) { return default; }
        public bool _OnRoundEnd_ChecKRetreat_b__1(SupportUnitModel s) { return default; }
        public __c__DisplayClass117_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass131_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unit;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__TryAddIncombatibleUnit_b__0_Internal_Boolean_PlayerUnitData_0;

        public BattleUnitModel unit { get { return default; } set { } }

        static __c__DisplayClass131_0() { }
        public __c__DisplayClass131_0() : base(default(System.IntPtr)) { }
        public bool _TryAddIncombatibleUnit_b__0(PlayerUnitData x) { return default; }
        public __c__DisplayClass131_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass156_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_actor;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitExceptAssistanceAlly_b__0_Internal_Boolean_BattleUnitModel_0;

        public BattleUnitModel actor { get { return default; } set { } }

        static __c__DisplayClass156_0() { }
        public __c__DisplayClass156_0() : base(default(System.IntPtr)) { }
        public bool _GetAliveUnitExceptAssistanceAlly_b__0(BattleUnitModel x) { return default; }
        public __c__DisplayClass156_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass159_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_instanceID;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetModelFromList_b__0_Internal_Boolean_BattleUnit_0;

        public int instanceID { get { return default; } set { } }
        public Il2CppSystem.Predicate<BattleUnit> __9__0 { get { return default; } set { } }

        static __c__DisplayClass159_0() { }
        public __c__DisplayClass159_0() : base(default(System.IntPtr)) { }
        public bool _GetModelFromList_b__0(BattleUnit x) { return default; }
        public __c__DisplayClass159_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass180_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_afterUpdateActivePassiveList;
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__1;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__2;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__3;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__1_Internal_Boolean_PassiveAbility_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__2_Internal_Boolean_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillAction_Passive_Lack_EgoGift_b__3_Internal_Boolean_PassiveModel_0;

        public List<PassiveAbility> afterUpdateActivePassiveList { get { return default; } set { } }
        public int i { get { return default; } set { } }
        public Il2CppSystem.Predicate<PassiveAbility> __9__1 { get { return default; } set { } }
        public Il2CppSystem.Predicate<BattleUnitModel> __9__2 { get { return default; } set { } }
        public Il2CppSystem.Predicate<PassiveModel> __9__3 { get { return default; } set { } }

        static __c__DisplayClass180_0() { }
        public __c__DisplayClass180_0() : base(default(System.IntPtr)) { }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__1(PassiveAbility x) { return default; }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__2(BattleUnitModel x) { return default; }
        public bool _UpdateSkillAction_Passive_Lack_EgoGift_b__3(PassiveModel x) { return default; }
        public __c__DisplayClass180_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass185_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_supportPassiveId;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSupportUnitModelByPassiveId_b__0_Internal_Boolean_SupportUnitModel_0;

        public int supportPassiveId { get { return default; } set { } }

        static __c__DisplayClass185_0() { }
        public __c__DisplayClass185_0() : base(default(System.IntPtr)) { }
        public bool _GetSupportUnitModelByPassiveId_b__0(SupportUnitModel x) { return default; }
        public __c__DisplayClass185_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass188_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_playerInstanceIdList;
        private static readonly System.IntPtr NativeFieldInfoPtr_playerInstanceIdList_ReturnPass;
        private static readonly System.IntPtr NativeFieldInfoPtr_enemyInstanceIdList;
        private static readonly System.IntPtr NativeFieldInfoPtr_enemyInstanceIdList_ReturnPass;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

        public List<int> playerInstanceIdList { get { return default; } set { } }
        public List<int> playerInstanceIdList_ReturnPass { get { return default; } set { } }
        public List<int> enemyInstanceIdList { get { return default; } set { } }
        public List<int> enemyInstanceIdList_ReturnPass { get { return default; } set { } }

        static __c__DisplayClass188_0() { }
        public __c__DisplayClass188_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass188_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass188_1 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass188_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__PlayBatonPassUIForBattleUnitView_b__0_Internal_Boolean_BattleUnitView_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass188_0 field_Public___c__DisplayClass188_0_0 { get { return default; } set { } }

        static __c__DisplayClass188_1() { }
        public __c__DisplayClass188_1() : base(default(System.IntPtr)) { }
        public bool _PlayBatonPassUIForBattleUnitView_b__0(BattleUnitView x) { return default; }
        public __c__DisplayClass188_1(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass188_2 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass188_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__PlayBatonPassUIForBattleUnitView_b__1_Internal_Boolean_BattleUnitView_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass188_0 field_Public___c__DisplayClass188_0_0 { get { return default; } set { } }

        static __c__DisplayClass188_2() { }
        public __c__DisplayClass188_2() : base(default(System.IntPtr)) { }
        public bool _PlayBatonPassUIForBattleUnitView_b__1(BattleUnitView x) { return default; }
        public __c__DisplayClass188_2(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass188_3 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass188_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__PlayBatonPassUIForBattleUnitView_b__2_Internal_Boolean_BattleUnitView_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass188_0 field_Public___c__DisplayClass188_0_0 { get { return default; } set { } }

        static __c__DisplayClass188_3() { }
        public __c__DisplayClass188_3() : base(default(System.IntPtr)) { }
        public bool _PlayBatonPassUIForBattleUnitView_b__2(BattleUnitView x) { return default; }
        public __c__DisplayClass188_3(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass188_4 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass188_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__PlayBatonPassUIForBattleUnitView_b__3_Internal_Boolean_BattleUnitView_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass188_0 field_Public___c__DisplayClass188_0_0 { get { return default; } set { } }

        static __c__DisplayClass188_4() { }
        public __c__DisplayClass188_4() : base(default(System.IntPtr)) { }
        public bool _PlayBatonPassUIForBattleUnitView_b__3(BattleUnitView x) { return default; }
        public __c__DisplayClass188_4(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass189_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_isPause;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnPauseAliveViewsInTutorial_b__0_Internal_Void_BattleUnitView_0;

        public bool isPause { get { return default; } set { } }

        static __c__DisplayClass189_0() { }
        public __c__DisplayClass189_0() : base(default(System.IntPtr)) { }
        public void _OnPauseAliveViewsInTutorial_b__0(BattleUnitView x) { }
        public __c__DisplayClass189_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass190_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_isPause;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnPauseAliveViews_b__0_Internal_Void_BattleUnitView_0;

        public bool isPause { get { return default; } set { } }

        static __c__DisplayClass190_0() { }
        public __c__DisplayClass190_0() : base(default(System.IntPtr)) { }
        public void _OnPauseAliveViews_b__0(BattleUnitView x) { }
        public __c__DisplayClass190_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass200_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_data;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ReturnToField_b__0_Internal_Boolean_SupportUnitModel_0;

        public RetreatData data { get { return default; } set { } }

        static __c__DisplayClass200_0() { }
        public __c__DisplayClass200_0() : base(default(System.IntPtr)) { }
        public bool _ReturnToField_b__0(SupportUnitModel x) { return default; }
        public __c__DisplayClass200_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass223_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_x;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__2_Internal_Boolean_BUFF_UNIQUE_KEYWORD_0;

        public BuffInfo x { get { return default; } set { } }

        static __c__DisplayClass223_0() { }
        public __c__DisplayClass223_0() : base(default(System.IntPtr)) { }
        public bool _OnRoundStartBuffAnnouncer_b__2(BUFF_UNIQUE_KEYWORD y) { return default; }
        public __c__DisplayClass223_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass223_1 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_x;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__3_Internal_Boolean_BUFF_UNIQUE_KEYWORD_0;

        public BuffInfo x { get { return default; } set { } }

        static __c__DisplayClass223_1() { }
        public __c__DisplayClass223_1() : base(default(System.IntPtr)) { }
        public bool _OnRoundStartBuffAnnouncer_b__3(BUFF_UNIQUE_KEYWORD y) { return default; }
        public __c__DisplayClass223_1(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass223_2 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_x;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__6_Internal_Boolean_BUFF_UNIQUE_KEYWORD_0;

        public BuffInfo x { get { return default; } set { } }

        static __c__DisplayClass223_2() { }
        public __c__DisplayClass223_2() : base(default(System.IntPtr)) { }
        public bool _OnRoundStartBuffAnnouncer_b__6(BUFF_UNIQUE_KEYWORD y) { return default; }
        public __c__DisplayClass223_2(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass223_3 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_x;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__7_Internal_Boolean_BUFF_UNIQUE_KEYWORD_0;

        public BuffInfo x { get { return default; } set { } }

        static __c__DisplayClass223_3() { }
        public __c__DisplayClass223_3() : base(default(System.IntPtr)) { }
        public bool _OnRoundStartBuffAnnouncer_b__7(BUFF_UNIQUE_KEYWORD y) { return default; }
        public __c__DisplayClass223_3(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass231_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unit;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__0_Internal_Boolean_SubBattleLog_State_0;

        public BattleUnit unit { get { return default; } set { } }

        static __c__DisplayClass231_0() { }
        public __c__DisplayClass231_0() : base(default(System.IntPtr)) { }
        public bool _UpdateViewStateBylog_b__0(SubBattleLog_State x) { return default; }
        public __c__DisplayClass231_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass231_1 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unit;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__4_Internal_Boolean_SubBattleLog_CharacterInfo_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__5_Internal_Boolean_SubBattleLog_State_0;

        public BattleUnit unit { get { return default; } set { } }

        static __c__DisplayClass231_1() { }
        public __c__DisplayClass231_1() : base(default(System.IntPtr)) { }
        public bool _UpdateViewStateBylog_b__4(SubBattleLog_CharacterInfo x) { return default; }
        public bool _UpdateViewStateBylog_b__5(SubBattleLog_State x) { return default; }
        public __c__DisplayClass231_1(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass231_2 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_part;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__1_Internal_Boolean_SubBattleLog_CharacterInfo_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__2_Internal_Boolean_SubBattleLog_State_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateViewStateBylog_b__3_Internal_Boolean_SubBattleLog_State_0;

        public BattleUnitModel_Abnormality_Part part { get { return default; } set { } }

        static __c__DisplayClass231_2() { }
        public __c__DisplayClass231_2() : base(default(System.IntPtr)) { }
        public bool _UpdateViewStateBylog_b__1(SubBattleLog_CharacterInfo x) { return default; }
        public bool _UpdateViewStateBylog_b__2(SubBattleLog_State x) { return default; }
        public bool _UpdateViewStateBylog_b__3(SubBattleLog_State x) { return default; }
        public __c__DisplayClass231_2(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass239_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_keyword;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveUnitIncludeFakeDeadFilterBuff_b__0_Internal_Boolean_BattleUnitModel_0;

        public BUFF_UNIQUE_KEYWORD keyword { get { return default; } set { } }

        static __c__DisplayClass239_0() { }
        public __c__DisplayClass239_0() : base(default(System.IntPtr)) { }
        public bool _GetAliveUnitIncludeFakeDeadFilterBuff_b__0(BattleUnitModel x) { return default; }
        public __c__DisplayClass239_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass240_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_keyword;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetAliveList_b__1_Internal_Boolean_BattleUnitModel_0;

        public BUFF_UNIQUE_KEYWORD keyword { get { return default; } set { } }

        static __c__DisplayClass240_0() { }
        public __c__DisplayClass240_0() : base(default(System.IntPtr)) { }
        public bool _GetAliveList_b__1(BattleUnitModel x) { return default; }
        public __c__DisplayClass240_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass245_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_faction;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetFrontUnit_b__0_Internal_Int32_BattleUnitModel_BattleUnitModel_0;

        public UNIT_FACTION faction { get { return default; } set { } }

        static __c__DisplayClass245_0() { }
        public __c__DisplayClass245_0() : base(default(System.IntPtr)) { }
        public int _GetFrontUnit_b__0(BattleUnitModel x, BattleUnitModel y) { return default; }
        public __c__DisplayClass245_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass246_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_faction;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetFrontUnitList_b__0_Internal_Int32_BattleUnitModel_BattleUnitModel_0;

        public UNIT_FACTION faction { get { return default; } set { } }

        static __c__DisplayClass246_0() { }
        public __c__DisplayClass246_0() : base(default(System.IntPtr)) { }
        public int _GetFrontUnitList_b__0(BattleUnitModel x, BattleUnitModel y) { return default; }
        public __c__DisplayClass246_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass247_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_faction;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetBackUnitList_b__0_Internal_Int32_BattleUnitModel_BattleUnitModel_0;

        public UNIT_FACTION faction { get { return default; } set { } }

        static __c__DisplayClass247_0() { }
        public __c__DisplayClass247_0() : base(default(System.IntPtr)) { }
        public int _GetBackUnitList_b__0(BattleUnitModel x, BattleUnitModel y) { return default; }
        public __c__DisplayClass247_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass249_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_participantList;
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetBackupPlayerIdList_b__0_Internal_Boolean_BattleUnitModel_0;

        public List<PlayerUnitData> participantList { get { return default; } set { } }
        public int i { get { return default; } set { } }
        public Il2CppSystem.Predicate<BattleUnitModel> __9__0 { get { return default; } set { } }

        static __c__DisplayClass249_0() { }
        public __c__DisplayClass249_0() : base(default(System.IntPtr)) { }
        public bool _GetBackupPlayerIdList_b__0(BattleUnitModel x) { return default; }
        public __c__DisplayClass249_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass250_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_participantList;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

        public BattleObjectManager __4__this { get { return default; } set { } }
        public List<PlayerUnitData> participantList { get { return default; } set { } }

        static __c__DisplayClass250_0() { }
        public __c__DisplayClass250_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass250_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass250_1 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass250_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSubstitutePlayerIdList_b__0_Internal_Boolean_BattleUnitModel_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass250_0 field_Public___c__DisplayClass250_0_0 { get { return default; } set { } }

        static __c__DisplayClass250_1() { }
        public __c__DisplayClass250_1() : base(default(System.IntPtr)) { }
        public bool _GetSubstitutePlayerIdList_b__0(BattleUnitModel x) { return default; }
        public __c__DisplayClass250_1(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass250_2 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_i;
        private static readonly System.IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass250_0_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSubstitutePlayerIdList_b__1_Internal_Boolean_BattleUnitModel_0;

        public int i { get { return default; } set { } }
        public __c__DisplayClass250_0 field_Public___c__DisplayClass250_0_0 { get { return default; } set { } }

        static __c__DisplayClass250_2() { }
        public __c__DisplayClass250_2() : base(default(System.IntPtr)) { }
        public bool _GetSubstitutePlayerIdList_b__1(BattleUnitModel x) { return default; }
        public __c__DisplayClass250_2(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass265_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_model;
        private static readonly System.IntPtr NativeFieldInfoPtr___9__0;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__DisableView_b__0_Internal_Boolean_BattleUnit_0;

        public BattleUnitModel model { get { return default; } set { } }
        public Il2CppSystem.Predicate<BattleUnit> __9__0 { get { return default; } set { } }

        static __c__DisplayClass265_0() { }
        public __c__DisplayClass265_0() : base(default(System.IntPtr)) { }
        public bool _DisableView_b__0(BattleUnit x) { return default; }
        public __c__DisplayClass265_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass269_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_formattedName;
        private static readonly System.IntPtr NativeFieldInfoPtr_onCompleted;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__LoadSkillViewEGOWin_b__0_Internal_Void_GameObject_0;

        public BattleObjectManager __4__this { get { return default; } set { } }
        public string formattedName { get { return default; } set { } }
        public Il2CppSystem.Action<GameObject> onCompleted { get { return default; } set { } }

        static __c__DisplayClass269_0() { }
        public __c__DisplayClass269_0() : base(default(System.IntPtr)) { }
        public void _LoadSkillViewEGOWin_b__0(GameObject x) { }
        public __c__DisplayClass269_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass278_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_view;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__BlockOtherView_b__0_Internal_Boolean_BattleUnitView_0;

        public BattleUnitView view { get { return default; } set { } }

        static __c__DisplayClass278_0() { }
        public __c__DisplayClass278_0() : base(default(System.IntPtr)) { }
        public bool _BlockOtherView_b__0(BattleUnitView x) { return default; }
        public __c__DisplayClass278_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass290_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unitId;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__SetBattleUnitViewInteractorByUnitId_b__0_Internal_Boolean_BattleUnitView_0;

        public int unitId { get { return default; } set { } }

        static __c__DisplayClass290_0() { }
        public __c__DisplayClass290_0() : base(default(System.IntPtr)) { }
        public bool _SetBattleUnitViewInteractorByUnitId_b__0(BattleUnitView x) { return default; }
        public __c__DisplayClass290_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass293_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_middleX;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetUnitsByPortraitOrder_b__0_Internal_Int32_BattleUnitModel_BattleUnitModel_0;

        public BattleObjectManager __4__this { get { return default; } set { } }
        public Il2CppSystem.Nullable<float> middleX { get { return default; } set { } }

        static __c__DisplayClass293_0() { }
        public __c__DisplayClass293_0() : base(default(System.IntPtr)) { }
        public int _GetUnitsByPortraitOrder_b__0(BattleUnitModel x, BattleUnitModel y) { return default; }
        public __c__DisplayClass293_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass61_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_excludeAnnouncerHashSet;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__Init_b__14_Internal_Boolean_Int32_0;

        public HashSet<int> excludeAnnouncerHashSet { get { return default; } set { } }

        static __c__DisplayClass61_0() { }
        public __c__DisplayClass61_0() : base(default(System.IntPtr)) { }
        public bool _Init_b__14(int x) { return default; }
        public __c__DisplayClass61_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass71_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unit;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetRetretedIndex_b__0_Internal_Boolean_RetreatData_0;

        public BattleUnitModel unit { get { return default; } set { } }

        static __c__DisplayClass71_0() { }
        public __c__DisplayClass71_0() : base(default(System.IntPtr)) { }
        public bool _GetRetretedIndex_b__0(RetreatData x) { return default; }
        public __c__DisplayClass71_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass72_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_participant;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CreateSupporterUnits_b__0_Internal_Boolean_BattleUnitModel_0;

        public PlayerUnitData participant { get { return default; } set { } }

        static __c__DisplayClass72_0() { }
        public __c__DisplayClass72_0() : base(default(System.IntPtr)) { }
        public bool _CreateSupporterUnits_b__0(BattleUnitModel x) { return default; }
        public __c__DisplayClass72_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass75_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_characterID;
        private static readonly System.IntPtr NativeFieldInfoPtr_instanceID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CreateSupportUnits_b__0_Internal_Boolean_SupportUnitModel_0;

        public int characterID { get { return default; } set { } }
        public int instanceID { get { return default; } set { } }

        static __c__DisplayClass75_0() { }
        public __c__DisplayClass75_0() : base(default(System.IntPtr)) { }
        public bool _CreateSupportUnits_b__0(SupportUnitModel s) { return default; }
        public __c__DisplayClass75_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass76_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_newSupporter;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CreateSupportUnits_b__0_Internal_Boolean_SupportUnitModel_0;

        public EnemyInfo newSupporter { get { return default; } set { } }

        static __c__DisplayClass76_0() { }
        public __c__DisplayClass76_0() : base(default(System.IntPtr)) { }
        public bool _CreateSupportUnits_b__0(SupportUnitModel s) { return default; }
        public __c__DisplayClass76_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass87_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_removeInstanceIDs;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__RemoveUnitByFactionAndInstanceID_b__0_Internal_Boolean_BattleUnit_0;

        public List<int> removeInstanceIDs { get { return default; } set { } }

        static __c__DisplayClass87_0() { }
        public __c__DisplayClass87_0() : base(default(System.IntPtr)) { }
        public bool _RemoveUnitByFactionAndInstanceID_b__0(BattleUnit x) { return default; }
        public __c__DisplayClass87_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class __c__DisplayClass89_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_abnormalityID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__CreateDeadScene_b__0_Internal_Void_GameObject_0;

        public BattleObjectManager __4__this { get { return default; } set { } }
        public int abnormalityID { get { return default; } set { } }

        static __c__DisplayClass89_0() { }
        public __c__DisplayClass89_0() : base(default(System.IntPtr)) { }
        public void _CreateDeadScene_b__0(GameObject x) { }
        public __c__DisplayClass89_0(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class _DestroyObjWithUnloadUnusedAsset_d__277 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___1__state;
        private static readonly System.IntPtr NativeFieldInfoPtr___2__current;
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_obj;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

        public int __1__state { get { return default; } set { } }
        public Il2CppSystem.Object __2__current { get { return default; } set { } }
        public BattleObjectManager __4__this { get { return default; } set { } }
        public GameObject obj { get { return default; } set { } }
        public virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent { get { return default; } }
        public virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent { get { return default; } }

        static _DestroyObjWithUnloadUnusedAsset_d__277() { }
        public _DestroyObjWithUnloadUnusedAsset_d__277(int _003C_003E1__state) : base(default(System.IntPtr)) { }
        public virtual void System_IDisposable_Dispose() { }
        public virtual bool MoveNext() { return default; }
        public virtual void System_Collections_IEnumerator_Reset() { }
        public _DestroyObjWithUnloadUnusedAsset_d__277(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class _GetAliveUnitModels_d__235 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___1__state;
        private static readonly System.IntPtr NativeFieldInfoPtr___2__current;
        private static readonly System.IntPtr NativeFieldInfoPtr___l__initialThreadId;
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_faction;
        private static readonly System.IntPtr NativeFieldInfoPtr___3__faction;
        private static readonly System.IntPtr NativeFieldInfoPtr_includeAssistance;
        private static readonly System.IntPtr NativeFieldInfoPtr___3__includeAssistance;
        private static readonly System.IntPtr NativeFieldInfoPtr___7__wrap1;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_BattleUnitModel__get_Current_Private_Virtual_Final_New_get_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_BattleUnitModel__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

        public int __1__state { get { return default; } set { } }
        public BattleUnitModel __2__current { get { return default; } set { } }
        public int __l__initialThreadId { get { return default; } set { } }
        public BattleObjectManager __4__this { get { return default; } set { } }
        public UNIT_FACTION faction { get { return default; } set { } }
        public UNIT_FACTION __3__faction { get { return default; } set { } }
        public bool includeAssistance { get { return default; } set { } }
        public bool __3__includeAssistance { get { return default; } set { } }
        public IEnumerator<BattleUnitModel> __7__wrap1 { get { return default; } set { } }
        public virtual BattleUnitModel System_002ECollections_002EGeneric_002EIEnumerator_003CBattleUnitModel_003E_002ECurrent { get { return default; } }
        public virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent { get { return default; } }

        static _GetAliveUnitModels_d__235() { }
        public _GetAliveUnitModels_d__235(int _003C_003E1__state) : base(default(System.IntPtr)) { }
        public virtual void System_IDisposable_Dispose() { }
        public virtual bool MoveNext() { return default; }
        public void __m__Finally1() { }
        public virtual void System_Collections_IEnumerator_Reset() { }
        public virtual IEnumerator<BattleUnitModel> System_Collections_Generic_IEnumerable_BattleUnitModel__GetEnumerator() { return default; }
        public virtual IEnumerator System_Collections_IEnumerable_GetEnumerator() { return default; }
        public _GetAliveUnitModels_d__235(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class _GetModels_d__146 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___1__state;
        private static readonly System.IntPtr NativeFieldInfoPtr___2__current;
        private static readonly System.IntPtr NativeFieldInfoPtr___l__initialThreadId;
        private static readonly System.IntPtr NativeFieldInfoPtr_faction;
        private static readonly System.IntPtr NativeFieldInfoPtr___3__faction;
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr___7__wrap1;
        private static readonly System.IntPtr NativeFieldInfoPtr___7__wrap2;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr___m__Finally3_Private_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_BattleUnitModel__get_Current_Private_Virtual_Final_New_get_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_BattleUnitModel__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_BattleUnitModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

        public int __1__state { get { return default; } set { } }
        public BattleUnitModel __2__current { get { return default; } set { } }
        public int __l__initialThreadId { get { return default; } set { } }
        public UNIT_FACTION faction { get { return default; } set { } }
        public UNIT_FACTION __3__faction { get { return default; } set { } }
        public BattleObjectManager __4__this { get { return default; } set { } }
        public Dictionary<UNIT_FACTION, List<BattleUnit>>.ValueCollection.Enumerator __7__wrap1 { get { return default; } set { } }
        public List<BattleUnit>.Enumerator __7__wrap2 { get { return default; } set { } }
        public virtual BattleUnitModel System_002ECollections_002EGeneric_002EIEnumerator_003CBattleUnitModel_003E_002ECurrent { get { return default; } }
        public virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent { get { return default; } }

        static _GetModels_d__146() { }
        public _GetModels_d__146(int _003C_003E1__state) : base(default(System.IntPtr)) { }
        public virtual void System_IDisposable_Dispose() { }
        public virtual bool MoveNext() { return default; }
        public void __m__Finally1() { }
        public void __m__Finally2() { }
        public void __m__Finally3() { }
        public virtual void System_Collections_IEnumerator_Reset() { }
        public virtual IEnumerator<BattleUnitModel> System_Collections_Generic_IEnumerable_BattleUnitModel__GetEnumerator() { return default; }
        public virtual IEnumerator System_Collections_IEnumerable_GetEnumerator() { return default; }
        public _GetModels_d__146(System.IntPtr pointer) : base(pointer) { }
    }

    public sealed class _LoadSkillViewEGORoutine_d__271 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr___1__state;
        private static readonly System.IntPtr NativeFieldInfoPtr___2__current;
        private static readonly System.IntPtr NativeFieldInfoPtr_formattedName;
        private static readonly System.IntPtr NativeFieldInfoPtr___4__this;
        private static readonly System.IntPtr NativeFieldInfoPtr_egoObj;
        private static readonly System.IntPtr NativeFieldInfoPtr_onCompleted;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

        public int __1__state { get { return default; } set { } }
        public Il2CppSystem.Object __2__current { get { return default; } set { } }
        public string formattedName { get { return default; } set { } }
        public BattleObjectManager __4__this { get { return default; } set { } }
        public GameObject egoObj { get { return default; } set { } }
        public Il2CppSystem.Action<GameObject> onCompleted { get { return default; } set { } }
        public virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent { get { return default; } }
        public virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent { get { return default; } }

        static _LoadSkillViewEGORoutine_d__271() { }
        public _LoadSkillViewEGORoutine_d__271(int _003C_003E1__state) : base(default(System.IntPtr)) { }
        public virtual void System_IDisposable_Dispose() { }
        public virtual bool MoveNext() { return default; }
        public virtual void System_Collections_IEnumerator_Reset() { }
        public _LoadSkillViewEGORoutine_d__271(System.IntPtr pointer) : base(pointer) { }
    }

    // Fields
    private static readonly System.IntPtr NativeFieldInfoPtr__SD_DEADSCENE_LABEL;
    private static readonly System.IntPtr NativeFieldInfoPtr__currTeamPosition;
    private static readonly System.IntPtr NativeFieldInfoPtr__currEnemyTeamPosition;
    private static readonly System.IntPtr NativeFieldInfoPtr_parryingTypo;
    private static readonly System.IntPtr NativeFieldInfoPtr_unitPrefab;
    private static readonly System.IntPtr NativeFieldInfoPtr_unitPrefab_Tutorial;
    private static readonly System.IntPtr NativeFieldInfoPtr_transform_unitParent;
    private static readonly System.IntPtr NativeFieldInfoPtr__SkillViewEGOPivot;
    private static readonly System.IntPtr NativeFieldInfoPtr__deadSceneList;
    private static readonly System.IntPtr NativeFieldInfoPtr__curSkillViewEGOObject;
    private static readonly System.IntPtr NativeFieldInfoPtr__curSkillViewEGO;
    private static readonly System.IntPtr NativeFieldInfoPtr__unitList;
    private static readonly System.IntPtr NativeFieldInfoPtr_supporterDict;
    private static readonly System.IntPtr NativeFieldInfoPtr__nextBattleUnitInstanceID;
    private static readonly System.IntPtr NativeFieldInfoPtr__allUnitDictionary;
    private static readonly System.IntPtr NativeFieldInfoPtr__testCharID;
    private static readonly System.IntPtr NativeFieldInfoPtr__createUnitQueue;
    private static readonly System.IntPtr NativeFieldInfoPtr__createPartUnitQueue;
    private static readonly System.IntPtr NativeFieldInfoPtr__removeUnitQueue;
    private static readonly System.IntPtr NativeFieldInfoPtr__deadUnitList;
    private static readonly System.IntPtr NativeFieldInfoPtr__exitAllyList;
    private static readonly System.IntPtr NativeFieldInfoPtr__exitEnemyList;
    private static readonly System.IntPtr NativeFieldInfoPtr__retreatForceReservationSet;
    private static readonly System.IntPtr NativeFieldInfoPtr__retreatReservationList;
    private static readonly System.IntPtr NativeFieldInfoPtr__retreatList;
    private static readonly System.IntPtr NativeFieldInfoPtr__battleAnnouncerId;
    private static readonly System.IntPtr NativeFieldInfoPtr_isOnNextWave;
    private static readonly System.IntPtr NativeFieldInfoPtr__roundDeathCount;
    private static readonly System.IntPtr NativeFieldInfoPtr__isSetOverrideEndDelay;
    private static readonly System.IntPtr NativeFieldInfoPtr__roundEndDelay;
    private static readonly System.IntPtr NativeFieldInfoPtr__roundEndDelay_Override;
    private static readonly System.IntPtr NativeFieldInfoPtr__roundStartDelay;
    private static readonly System.IntPtr NativeFieldInfoPtr__crazyActivatedRecord;
    private static readonly System.IntPtr NativeFieldInfoPtr__suicideActivatedRecord;
    private static readonly System.IntPtr NativeFieldInfoPtr__random;
    private static readonly System.IntPtr NativeFieldInfoPtr__randomSpeedForAlly;
    private static readonly System.IntPtr NativeFieldInfoPtr_isNotRefreshPosition;
    private static readonly System.IntPtr NativeFieldInfoPtr_killSwitchObjects;
    private static readonly System.IntPtr NativeFieldInfoPtr__isKillSwitchOn;
    private static readonly System.IntPtr NativeFieldInfoPtr_viewFocusInfos_RoundEnd;
    private static readonly System.IntPtr NativeFieldInfoPtr__views;
    private static readonly System.IntPtr NativeFieldInfoPtr__exceptionBuffList;
    private static readonly System.IntPtr NativeFieldInfoPtr__skillViewEGOCache;
    private static readonly System.IntPtr NativeFieldInfoPtr__LABEL_SKILL;
    private static readonly System.IntPtr NativeFieldInfoPtr_del;
    private static readonly System.IntPtr NativeFieldInfoPtr_KILLSWITCH_IGNORE_TAG;
    private static readonly System.IntPtr NativeFieldInfoPtr__checkAliveViewList;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SkillViewEGOPivot_Public_get_Transform_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_NextBattleUnitInstanceID_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_battleAnnouncerId_Public_get_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_RoundDeathCount_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsSetOverrideEndDelay_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_RoundEndDelay_Public_get_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_RoundEndDelayOverride_Public_get_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_RoundStartDelay_Public_get_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_IsKillSwitchOn_Public_get_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetFixedAnnouncerId_Public_Boolean_byref_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExcludeAnnouncerIdHashSet_Public_Boolean_byref_HashSet_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleAnnouncerID_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleAnnouncerIDList_Public_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearBattleAnnouncerIDList_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryCreateAllyUnitByCharacterId_Public_BattleUnitModel_PlayerUnitFormation_Int32_BattleUnitModelFactory_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitializeFirstTurnRandom_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAllyUnits_Public_Void_PlayerUnitFormation_Int32_Int32_BattleUnitModelFactory_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRetretedIndex_Public_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupporterUnits_Public_Void_PlayerUnitFormation_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAllyUnits_Private_Void_List_1_PlayerUnitData_BattleUnitModelFactory_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetFirstTurnSeed_Private_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupportUnits_Public_Void_List_1_PlayerInfo_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupportUnits_Public_Void_List_1_EnemyInfo_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreatePlayerSupportUnit_Public_SupportUnitModel_PersonalityStaticData_Int32_Int32_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemySupportUnit_Public_SupportUnitModel_Int32_Int32_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupportUnitInUserData_Public_Void_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSupportUnit_Private_SupportUnitModel_UnitDataModel_UNIT_FACTION_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemyUnits_Public_List_1_BattleUnitModel_List_1_EnemyDataByStage_Int32_UNIT_POSITION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemySupportUnits_Public_Void_List_1_EnemyDataByStage_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveAllEnemySupportUnits_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveAllPlayerSupportUnits_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveAllPlayerParticipantUnits_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateSaveDataInBattle_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveUnitByFactionAndInstanceID_Public_Void_UNIT_FACTION_Int32_UNIT_POSITION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveEnemyUnits_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateDeadScene_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetDeadScene_Public_CharacterAppearanceDeadScene_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateTutorialUnit_Public_Int32_Int32_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_Ego_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAllyUnit_Private_BattleUnitModel_PlayerUnitData_BattleUnitModelFactory_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemyUnit_Public_BattleUnitModel_Int32_Int32_Int32_Int32_Int32_SaveDataForEach_UNIT_POSITION_Nullable_1_Vector3_IBattleSavedState_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ApplySaveDataAfterCreate_Public_Void_BattleUnitModel_Abnormality_SaveDataForEach_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ApplySaveDataForAb_Private_Void_BattleUnitModel_Abnormality_SaveDataForEach_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ApplySaveDataForPart_Private_Void_BattleUnitModel_Abnormality_SaveDataForEach_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ApplySaveDataForPart_Private_Void_BattleUnitModel_Abnormality_IBattleSavedState_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAssistantInStage_Public_BattleUnitModel_GenerationData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAssistantUnit_Public_BattleUnitModel_Int32_Int32_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateEnemyInStage_Public_BattleUnitModel_GenerationData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreatePartUnitInStage_Public_BattleUnitModel_GenerationData_BattleUnitModel_Abnormality_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ClearEnqueuedCreateUnits_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCreateUnit_Public_Void_GenerationData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetWaitingCreateUnitCount_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCreatePartUnit_Public_Void_GenerationData_BattleUnitModel_Abnormality_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueRemoveUnitInstanceID_Public_Void_UNIT_FACTION_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_FlushAddUnitAllQueue_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_FlushAddUnitOnlyQueue_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_FlushAddPartOnlyQueue_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSkill_Public_Boolean_BattleUnitModel_Il2CppStructArray_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSkillIncludeActionID_Public_Boolean_BattleUnitModel_Il2CppStructArray_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ForceCreateUnitsInQueue_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateAllUnitinQueue_Private_List_1_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RemoveAllUnitInQueue_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndTurn_After_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_ChecKRetreat_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetReadyUnitCount_Private_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalReadyNumber_Public_Int32_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetReadyNumber_Public_Int32_UNIT_FACTION_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddForceReserveRetreat_Public_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CancelReservateForRetreat_Public_Boolean_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryReservateForRetreat_Public_Boolean_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_RETURN_TYPE_PRIORITY_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryChangeReturnableState_Public_Boolean_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_After_Model_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_Before_View_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_After_View_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttackOtherUnit_Public_Void_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieUnit_Public_Void_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRetreatUnit_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_TryAddIncombatibleUnit_Private_Void_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReleaseStandByOtherUnit_Public_Void_BattleUnitModel_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnReturnToFieldOtherUnit_Public_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnLoseDuelOtherUnit_Public_Void_BattleActionModel_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackDamageUnit_Public_Void_BattleActionModel_Int32_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnUseBloodDinnerUnit_Public_Void_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardSin_Public_Void_BattleUnitModel_UnitSinModel_BATTLE_EVENT_TIMING_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTakeBuffTurnAdderOtherUnit_Public_Int32_BattleUnitModel_BattleActionModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightBeforeAnyUnitGiveBuffBySkill_Public_Void_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_SkillModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterAnyUnitGiveBuffBySkill_Public_Void_BattleUnitModel_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_SkillModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterAnyUnitGetAnyBuff_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_BattleUnitModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RightAfterAnyUnitFailingGetAnyBuff_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Int32_Int32_BattleUnitModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBurstReactiveActivatedAnyUnit_Public_Void_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_BATTLE_EVENT_TIMING_BattleActionModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ReturnToFormation_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAssistantList_Public_List_1_BattleUnitModel_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModels_Public_IEnumerable_1_BattleUnitModel_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelList_Public_List_1_BattleUnitModel_UNIT_FACTION_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitDataModelList_Public_List_1_UnitDataModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExitAllies_Public_List_1_PlayerInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetExitEnemies_Public_List_1_EnemyInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ForceToDoNotEndGame_Public_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelList_Public_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelListWithException_Public_List_1_BattleUnitModel_BattleUnitModel_Boolean_Il2CppReferenceArray_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetChoiceEventModelList_Public_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveAllyExceptSelf_Public_List_1_BattleUnitModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitExceptAssistanceAlly_Public_List_1_BattleUnitModel_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDeadUnitViewList_Public_List_1_BattleUnitView_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModel_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelFromList_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelByUnitID_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelByUnitOrSkinID_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelByParticipateOrder_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewByParticipateOrder_Public_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModelByCharacterID_Public_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewByUniqueCharacterID_Public_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewByUnitID_Public_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewByUnitOrSkinID_Public_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveViewList_Public_List_1_BattleUnitView_UNIT_FACTION_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewList_Public_List_1_BattleUnitView_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewList_Public_List_1_BattleUnitView_List_1_SubBattleLog_CharacterInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewList_Public_List_1_BattleUnitView_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetModel_Public_BattleUnitModel_BattleUnitView_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetView_Public_BattleUnitView_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewAppaearance_Public_CharacterAppearance_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetViewAppaearance_Public_CharacterAppearance_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomAliveView_Public_BattleUnitView_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomAliveViewWithActionable_Public_BattleUnitView_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTargettingCountByBattleUnitModel_Public_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRealTargettingCountByBattleUnitModel_Public_Int32_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateSkillAction_Passive_Lack_EgoGift_Public_Void_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsRetreatedUnit_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePassiveState_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSupportUnitModels_Public_List_1_SupportUnitModel_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeState_Public_Void_UNIT_FACTION_Guid_Int32_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSupportUnitModelByPassiveId_Public_SupportUnitModel_UNIT_FACTION_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetView_Public_BattleUnitView_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleCharacterState_Public_BattleUnitViewState_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_PlayBatonPassUIForBattleUnitView_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPauseAliveViewsInTutorial_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnPauseAliveViews_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageStart_Model_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageStart_View_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWaveStart_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWaveEnd_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnNextWave_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RefreshRandomValue_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnSettingIncontrollableUnitTargets_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRetreatData_Public_List_1_RetreatData_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Prepare_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ReturnToField_Private_Void_RetreatData_Int32_List_1_OnReleaseStandByOrOnReturnData_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_Before_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SwapSpeedBetweenAllies_Private_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_After_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_After_Event_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_After_Event_Pattern_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_CheckTransformState_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_SaveThisTurnState_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_CheckMentalState_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Enemy_Pick_Skills_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Assistant_Pick_Skills_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_Model_AbilitiesRelatedSlotState_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_View_AfterChoice_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RefreshPosition_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetDisableRefreshPosition_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_View_Before_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_View_After_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_View_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCompleteCommand_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStartAfterChoiceAbility_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStartBuffAnnouncer_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEndAbilityTypo_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleStartAbility_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleStart_Model_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleStart_View_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleEnd_Model_Public_Void_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBattleStart_ViewAfter_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStageEnd_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateViewStateBylog_Public_Void_List_1_SubBattleLog_State_List_1_SubBattleLog_CharacterInfo_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateViewState_Public_Void_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddFocusingInRoundEnd_Public_Void_ViewFocusInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveList_Public_List_1_BattleUnitModel_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitModels_Public_IEnumerable_1_BattleUnitModel_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitIncludeFakeDead_Public_List_1_BattleUnitModel_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitIncludeDisappeared_Public_List_1_BattleUnitModel_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitIncludeDisappearedOrFakeDead_Public_List_1_BattleUnitModel_Boolean_UNIT_FACTION_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveUnitIncludeFakeDeadFilterBuff_Public_List_1_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveList_Public_List_1_BattleUnitModel_BUFF_UNIQUE_KEYWORD_Int32_Boolean_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveListExceptAbnormalitySelf_Public_List_1_BattleUnitModel_UNIT_FACTION_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveListExceptAbnormalityPart_Public_List_1_BattleUnitModel_UNIT_FACTION_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveEnemyExceptAbnormalityPart_Public_List_1_BattleUnitModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAliveListExceptSelf_Public_List_1_BattleUnitModel_BattleUnitModel_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetFrontUnit_Public_BattleUnitModel_UNIT_FACTION_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetFrontUnitList_Public_List_1_BattleUnitModel_UNIT_FACTION_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBackUnitList_Public_List_1_BattleUnitModel_UNIT_FACTION_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGeburaSelectableUnitList_Public_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBackupPlayerIdList_Public_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSubstitutePlayerIdList_Public_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomAliveAliyCharacterWithNoWeridStatus_Public_BattleUnitView_byref_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGiveBuffUnitsAtOneTurn_Public_Boolean_BATTLE_EVENT_TIMING_byref_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetGiveBuffUnitsAtOneCoin_Public_Boolean_BATTLE_EVENT_TIMING_byref_List_1_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAbnormalities_Public_List_1_BattleUnitModel_Abnormality_Boolean_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ArrangeTeamPosition_Private_Void_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetTeamPosition_Public_Void_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetTeamPosition_Public_Void_UNIT_FACTION_TeamPosition_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetEnemyTeamPofsition_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerTeamPosition_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTeamPosition_Public_TeamPosition_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTeamPositionID_Private_Int32_UNIT_FACTION_StageModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetTeamPositionByID_Public_TeamPosition_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPositionCameraFocusZ_Public_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPositionCameraFocusY_Public_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_DisableView_Public_Void_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_DestroyView_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_LoadSkillViewEGOWin_Public_Void_String_Action_1_GameObject_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_LoadSkillViewEGO_Public_Void_String_Action_1_GameObject_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_LoadSkillViewEGORoutine_Public_IEnumerator_GameObject_String_Action_1_GameObject_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillViewEGO_Public_GameObject_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetCurrentSkillViewEGOScript_Public_Void_BattleSkillViewEGOBase_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentSkillViewEGO_Public_BattleSkillViewEGOBase_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_DestroyObjWithUnloadUnusedAsset_Public_IEnumerator_GameObject_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_BlockOtherView_Public_Void_List_1_BattleUnitView_VIEW_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddUnit_Public_Void_BattleUnitModel_Int32_Int32_Nullable_1_Vector3_IBattleSavedState_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddAbnormalityPartUnit_Public_Void_BattleUnitModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddToDictionary_Private_Void_BattleUnit_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateBattleUnitView_Private_BattleUnitView_BattleUnitModel_Int32_Int32_Int32_Nullable_1_Vector3_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CreateBattleUnitView_Tutorial_Private_BattleUnitView_BattleUnitModel_Int32_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitUIManager_Public_BattleUnitUIManager_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitUIManagerById_Public_BattleUnitUIManager_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetTestCharID_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeedRatio_Public_Single_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleUnitViewInteractorIsActive_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetBattleUnitViewInteractor_Public_Void_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetBattleUnitViewInteractorByUnitId_Public_Void_Int32_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleUnitViewUpperUIActive_Public_UI_SETTING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetBattleUnitViewUpperUIActive_Public_Void_UI_SETTING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitsByPortraitOrder_Private_List_1_BattleUnitModel_UNIT_FACTION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CompareBreakedPlayersForPortrait_Public_Int32_BattleUnitModel_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPrevUnitsByPortrait_Public_List_1_BattleUnitModel_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetNextUnitsByPortrait_Public_List_1_BattleUnitModel_BattleUnitModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAllAbUnitUnLockInformation_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsSupporterPassiveActive_Public_Boolean_UNIT_FACTION_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartCoroutine_Public_Void_IEnumerator_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsCrazyActivated_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsSuicideActivated_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddCrazyRecord_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddSuicideRecord_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetRoundStartDelay_Public_Void_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetRoundEndDelay_Public_Void_Single_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetBattlerModelLog_Public_List_1_BattlerModelLog_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartRunBattle_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnChangeMpForOther_Public_Void_BattleUnitModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeMpDamageForOther_Public_Void_BattleUnitModel_BattleUnitModel_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BUFF_UNIQUE_KEYWORD_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterTryTakeMpHealForOther_Public_Void_BattleUnitModel_BattleUnitModel_Int32_Int32_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_KillSwitch_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_KillObjects_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddKillSwitchObject_Public_Void_GameObject_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckAliveViewStart_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_CheckAnyViewAnimatonRunning_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAddBattleAction_Public_Void_SinActionModel_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRemoveBattleAction_Public_Void_SinActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnCloseWaveStartTypo_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__223_0_Private_Boolean_BuffInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__223_1_Private_Boolean_BuffInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__223_4_Private_Boolean_BuffInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__OnRoundStartBuffAnnouncer_b__223_5_Private_Boolean_BuffInfo_0;

    // Properties
    public static string _SD_DEADSCENE_LABEL { get { return default; } set { } }
    public TeamPosition _currTeamPosition { get { return default; } set { } }
    public TeamPosition _currEnemyTeamPosition { get { return default; } set { } }
    public GameObject parryingTypo { get { return default; } set { } }
    public BattleUnitView unitPrefab { get { return default; } set { } }
    public BattleUnitView_Tutorial unitPrefab_Tutorial { get { return default; } set { } }
    public Transform transform_unitParent { get { return default; } set { } }
    public Transform _SkillViewEGOPivot { get { return default; } set { } }
    public Dictionary<int, CharacterAppearanceDeadScene> _deadSceneList { get { return default; } set { } }
    public GameObject _curSkillViewEGOObject { get { return default; } set { } }
    public BattleSkillViewEGOBase _curSkillViewEGO { get { return default; } set { } }
    public Dictionary<UNIT_FACTION, List<BattleUnit>> _unitList { get { return default; } set { } }
    public ListedDict<UNIT_FACTION, SupportUnitModel> supporterDict { get { return default; } set { } }
    public int _nextBattleUnitInstanceID { get { return default; } set { } }
    public Dictionary<int, BattleUnit> _allUnitDictionary { get { return default; } set { } }
    public int _testCharID { get { return default; } set { } }
    public Queue<GenerationData> _createUnitQueue { get { return default; } set { } }
    public Queue<Il2CppSystem.ValueTuple<GenerationData, BattleUnitModel_Abnormality>> _createPartUnitQueue { get { return default; } set { } }
    public Queue<GenerationData> _removeUnitQueue { get { return default; } set { } }
    public List<BattleUnitModel> _deadUnitList { get { return default; } set { } }
    public List<PlayerInfo> _exitAllyList { get { return default; } set { } }
    public List<EnemyInfo> _exitEnemyList { get { return default; } set { } }
    public Dictionary<BattleUnitModel, BATTLE_EVENT_TIMING> _retreatForceReservationSet { get { return default; } set { } }
    public List<RetreatReservationData> _retreatReservationList { get { return default; } set { } }
    public List<RetreatData> _retreatList { get { return default; } set { } }
    public List<int> _battleAnnouncerId { get { return default; } set { } }
    public bool isOnNextWave { get { return default; } set { } }
    public int _roundDeathCount { get { return default; } set { } }
    public bool _isSetOverrideEndDelay { get { return default; } set { } }
    public float _roundEndDelay { get { return default; } set { } }
    public float _roundEndDelay_Override { get { return default; } set { } }
    public float _roundStartDelay { get { return default; } set { } }
    public Dictionary<int, byte> _crazyActivatedRecord { get { return default; } set { } }
    public Dictionary<int, byte> _suicideActivatedRecord { get { return default; } set { } }
    public Il2CppSystem.Random _random { get { return default; } set { } }
    public Il2CppStructArray<int> _randomSpeedForAlly { get { return default; } set { } }
    public bool isNotRefreshPosition { get { return default; } set { } }
    public List<GameObject> killSwitchObjects { get { return default; } set { } }
    public bool _isKillSwitchOn { get { return default; } set { } }
    public List<ViewFocusInfo> viewFocusInfos_RoundEnd { get { return default; } set { } }
    public HashSet<BattleUnitView> _views { get { return default; } set { } }
    public List<BUFF_UNIQUE_KEYWORD> _exceptionBuffList { get { return default; } set { } }
    public Dictionary<string, GameObject> _skillViewEGOCache { get { return default; } set { } }
    public static string _LABEL_SKILL { get { return default; } set { } }
    public DelegateEvent del { get { return default; } set { } }
    public static string KILLSWITCH_IGNORE_TAG { get { return default; } set { } }
    public List<BattleUnitView> _checkAliveViewList { get { return default; } set { } }
    public Transform SkillViewEGOPivot { get { return default; } }
    public int NextBattleUnitInstanceID { get { return default; } }
    public List<int> battleAnnouncerId { get { return default; } }
    public int RoundDeathCount { get { return default; } }
    public bool IsSetOverrideEndDelay { get { return default; } }
    public float RoundEndDelay { get { return default; } }
    public float RoundEndDelayOverride { get { return default; } }
    public float RoundStartDelay { get { return default; } }
    public bool IsKillSwitchOn { get { return default; } }

    // Methods
    static BattleObjectManager() { }
    public void Init() { }
    public bool GetFixedAnnouncerId(ref List<int> announcerList) { return default; }
    public bool GetExcludeAnnouncerIdHashSet(out HashSet<int> excludeAnnouncerHashSet) { excludeAnnouncerHashSet = default; return default; }
    public int GetBattleAnnouncerID() { return default; }
    public List<int> GetBattleAnnouncerIDList() { return default; }
    public void ClearBattleAnnouncerIDList() { }
    public virtual void RandomizeCryptoKey() { }
    public BattleUnitModel TryCreateAllyUnitByCharacterId(PlayerUnitFormation formation, int targetCharacterId, BattleUnitModelFactory factory) { return default; }
    public void InitializeFirstTurnRandom() { }
    public void CreateAllyUnits(PlayerUnitFormation formation, int startIndex, int participantNum, BattleUnitModelFactory factory) { }
    public int GetRetretedIndex(BattleUnitModel unit) { return default; }
    public void CreateSupporterUnits(PlayerUnitFormation formation) { }
    public void CreateAllyUnits(List<PlayerUnitData> sortedParticipants, BattleUnitModelFactory factory) { }
    public int GetFirstTurnSeed(int characterID) { return default; }
    public void CreateSupportUnits(List<PlayerInfo> supporters, List<BattleUnitModel> addedUnits) { }
    public void CreateSupportUnits(List<EnemyInfo> newSupporters, List<BattleUnitModel> addedUnits) { }
    public SupportUnitModel CreatePlayerSupportUnit(PersonalityStaticData data, int level, int syncLevel, bool checkGacksungIllust, int relatedUnitInstanceID) { return default; }
    public SupportUnitModel CreateEnemySupportUnit(int unitID, int unitLevel, int unitSyncLevel, int relatedUnitinstanceID) { return default; }
    public void CreateSupportUnitInUserData(int id, int relatedUnitinstanceID = -1) { }
    public SupportUnitModel CreateSupportUnit(UnitDataModel dataModel, UNIT_FACTION faction, int relatedUnitinstanceID) { return default; }
    public List<BattleUnitModel> CreateEnemyUnits(List<EnemyDataByStage> enemyPerWaveList, int waveIndex, UNIT_POSITION position) { return default; }
    public void CreateEnemySupportUnits(List<EnemyDataByStage> supportList) { }
    public void RemoveAllEnemySupportUnits() { }
    public void RemoveAllPlayerSupportUnits() { }
    public void RemoveAllPlayerParticipantUnits() { }
    public void CreateSaveDataInBattle() { }
    public void RemoveUnitByFactionAndInstanceID(UNIT_FACTION faction, int targetInstanceID, UNIT_POSITION position) { }
    public void RemoveEnemyUnits() { }
    public void CreateDeadScene(int abnormalityID) { }
    public CharacterAppearanceDeadScene SetDeadScene(BattleUnitView view, int deadSceneId) { return default; }
    public int CreateTutorialUnit(int id, int defaultEgoId, int participateOrder, int awakenLevel = 1, int level = 1, Il2CppReferenceArray<Ego> egos = null) { return default; }
    public BattleUnitModel CreateAllyUnit(PlayerUnitData unit, BattleUnitModelFactory factory) { return default; }
    public BattleUnitModel CreateEnemyUnit(int id, int level, int syncLevel, int waveIndex, int firstTurnSeed, SaveDataForEach saveDataOrNull, UNIT_POSITION position, Il2CppSystem.Nullable<Vector3> startPoint = null, IBattleSavedState battleSavedData = null) { return default; }
    public void ApplySaveDataAfterCreate(BattleUnitModel_Abnormality abnormality, SaveDataForEach saveDataOrNull) { }
    public void ApplySaveDataForAb(BattleUnitModel_Abnormality unit, SaveDataForEach saveDataOrNull) { }
    public void ApplySaveDataForPart(BattleUnitModel_Abnormality unit, SaveDataForEach saveDataOrNull) { }
    public void ApplySaveDataForPart(BattleUnitModel_Abnormality unit, IBattleSavedState battleSavedData) { }
    public BattleUnitModel CreateAssistantInStage(GenerationData data) { return default; }
    public BattleUnitModel CreateAssistantUnit(int id, int level, int syncLevel, int firstTurnSeed) { return default; }
    public BattleUnitModel CreateEnemyInStage(GenerationData data) { return default; }
    public BattleUnitModel CreatePartUnitInStage(GenerationData data, BattleUnitModel_Abnormality abno, BATTLE_EVENT_TIMING timing) { return default; }
    public void ClearEnqueuedCreateUnits() { }
    public void EnqueueCreateUnit(GenerationData data) { }
    public int GetWaitingCreateUnitCount() { return default; }
    public void EnqueueCreatePartUnit(GenerationData data, BattleUnitModel_Abnormality abno) { }
    public void EnqueueRemoveUnitInstanceID(UNIT_FACTION faction, int instanceID, int waveIndex) { }
    public void FlushAddUnitAllQueue() { }
    public void FlushAddUnitOnlyQueue() { }
    public void FlushAddPartOnlyQueue() { }
    public bool HasSkill(BattleUnitModel model, Il2CppStructArray<int> skills = null) { return default; }
    public bool HasSkillIncludeActionID(BattleUnitModel model, Il2CppStructArray<int> skills = null) { return default; }
    public void ForceCreateUnitsInQueue(BATTLE_EVENT_TIMING timing) { }
    public List<BattleUnitModel> CreateAllUnitinQueue(BATTLE_EVENT_TIMING timing) { return default; }
    public void RemoveAllUnitInQueue() { }
    public void OnEndTurn_After() { }
    public void OnRoundEnd(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd_ChecKRetreat(BATTLE_EVENT_TIMING timing) { }
    public int GetReadyUnitCount(UNIT_FACTION faction) { return default; }
    public int GetTotalReadyNumber(UNIT_FACTION faction) { return default; }
    public int GetReadyNumber(UNIT_FACTION faction, int characterID) { return default; }
    public void AddForceReserveRetreat(BattleUnitModel retreatUnit, BATTLE_EVENT_TIMING timing) { }
    public bool CancelReservateForRetreat(BattleUnitModel retreatUnit) { return default; }
    public bool TryReservateForRetreat(BattleUnitModel retreatUnit, BattleUnitModel triggerUnit, BUFF_UNIQUE_KEYWORD retreatKeyword, RetreatReservationData.RETURN_TYPE returnType = RetreatReservationData.RETURN_TYPE.AFTER, RetreatReservationData.PRIORITY priority = RetreatReservationData.PRIORITY.Normal, BATTLE_EVENT_TIMING timing = BATTLE_EVENT_TIMING.NONE) { return default; }
    public bool TryChangeReturnableState(BattleUnitModel targetUnit, bool canReturnToField) { return default; }
    public void OnRoundEnd_After_Model(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundEnd_Before_View() { }
    public void OnRoundEnd_After_View(BATTLE_EVENT_TIMING timing) { }
    public void OnEndAttackOtherUnit(BattleActionModel attackerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnDieUnit(BattleUnitModel killer, BattleUnitModel dead, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE dmgSrcType, BUFF_UNIQUE_KEYWORD keyword) { }
    public void OnRetreatUnit(BattleUnitModel retreatUnit, BUFF_UNIQUE_KEYWORD keyword, BATTLE_EVENT_TIMING timing) { }
    public void TryAddIncombatibleUnit(BattleUnitModel unit, bool isDead) { }
    public void OnReleaseStandByOtherUnit(BattleUnitModel addedUnit, List<BattleUnitModel> addedUnitList) { }
    public void OnReturnToFieldOtherUnit(BattleUnitModel returnUnit, int retreatTurn, BATTLE_EVENT_TIMING timing) { }
    public void OnLoseDuelOtherUnit(BattleActionModel loserAction, BattleActionModel winnerAction, BATTLE_EVENT_TIMING timing) { }
    public void OnTakeAttackDamageUnit(BattleActionModel action, int realDmg, int hpDamage, BattleUnitModel attackedUnit, BATTLE_EVENT_TIMING timing) { }
    public void OnUseBloodDinnerUnit(BattleUnitModel usedUnit, int stack, BATTLE_EVENT_TIMING timing) { }
    public void OnDiscardSin(BattleUnitModel discardUnit, UnitSinModel sin, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull) { }
    public int GetTakeBuffTurnAdderOtherUnit(BattleUnitModel taker, BattleActionModel action, BUFF_UNIQUE_KEYWORD keyword, int originalTurn, BATTLE_EVENT_TIMING timing) { return default; }
    public void RightBeforeAnyUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
    public void RightAfterAnyUnitGiveBuffBySkill(BattleUnitModel giver, BattleUnitModel target, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, SkillModel skill, BATTLE_EVENT_TIMING timing) { }
    public void RightAfterAnyUnitGetAnyBuff(BattleUnitModel receiver, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, int activeRound, BattleUnitModel giverOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, int overStack, int overTurn) { }
    public void RightAfterAnyUnitFailingGetAnyBuff(BattleUnitModel receiver, BUFF_UNIQUE_KEYWORD bufKeyword, int stack, int turn, int activeRound, BattleUnitModel giverOrNull, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing, int overStack, int overTurn) { }
    public void OnBurstReactiveActivatedAnyUnit(BattleUnitModel buffOwner, BUFF_UNIQUE_KEYWORD keyword, int loseStack, BATTLE_EVENT_TIMING timing, BattleActionModel actionOrNull, BattleUnitModel giverOrNull) { }
    public void ReturnToFormation() { }
    public List<BattleUnitModel> GetAssistantList(UNIT_FACTION faction) { return default; }
    public IEnumerable<BattleUnitModel> GetModels(UNIT_FACTION faction) { return default; }
    public List<BattleUnitModel> GetModelList(UNIT_FACTION faction, bool includeAssstance) { return default; }
    public List<UnitDataModel> GetUnitDataModelList() { return default; }
    public List<PlayerInfo> GetExitAllies() { return default; }
    public List<EnemyInfo> GetExitEnemies() { return default; }
    public bool ForceToDoNotEndGame(UNIT_FACTION faction) { return default; }
    public List<BattleUnitModel> GetModelList() { return default; }
    public List<BattleUnitModel> GetModelListWithException(BattleUnitModel actor, bool includeAlly = true, Il2CppReferenceArray<BattleUnitModel> units = null) { return default; }
    public List<BattleUnitModel> GetChoiceEventModelList() { return default; }
    public List<BattleUnitModel> GetAliveAllyExceptSelf(BattleUnitModel actor) { return default; }
    public List<BattleUnitModel> GetAliveUnitExceptAssistanceAlly(BattleUnitModel actor, bool exceptSelf) { return default; }
    public List<BattleUnitView> GetDeadUnitViewList(bool isDisableDieInView = true) { return default; }
    public BattleUnitModel GetModel(int instanceID) { return default; }
    public BattleUnitModel GetModelFromList(int instanceID) { return default; }
    public BattleUnitModel GetModelByUnitID(int characterID) { return default; }
    public BattleUnitModel GetModelByUnitOrSkinID(int unitOrSkinID) { return default; }
    public BattleUnitModel GetModelByParticipateOrder(int participateOrder) { return default; }
    public BattleUnitView GetViewByParticipateOrder(int participateOrder) { return default; }
    public BattleUnitModel GetModelByCharacterID(int uniqueCharacterID) { return default; }
    public BattleUnitView GetViewByUniqueCharacterID(int uniqueCharacterID) { return default; }
    public BattleUnitView GetViewByUnitID(int unitID) { return default; }
    public BattleUnitView GetViewByUnitOrSkinID(int unitOrSkinID) { return default; }
    public List<BattleUnitView> GetAliveViewList(UNIT_FACTION faction = UNIT_FACTION.NONE, bool isIncludeDisableDie = false, bool isIncludeAssist = false) { return default; }
    public List<BattleUnitView> GetViewList(UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitView> GetViewList(List<SubBattleLog_CharacterInfo> infos) { return default; }
    public List<BattleUnitView> GetViewList(List<int> instanceIDS) { return default; }
    public BattleUnitModel GetModel(BattleUnitView view) { return default; }
    public BattleUnitView GetView(BattleUnitModel model) { return default; }
    public CharacterAppearance GetViewAppaearance(BattleUnitModel model) { return default; }
    public CharacterAppearance GetViewAppaearance(int instanceid) { return default; }
    public BattleUnitView GetRandomAliveView(UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public BattleUnitView GetRandomAliveViewWithActionable(UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public int GetTargettingCountByBattleUnitModel(BattleUnitModel battleUnitModel) { return default; }
    public int GetRealTargettingCountByBattleUnitModel(BattleUnitModel battleUnitModel) { return default; }
    public void UpdateSkillAction_Passive_Lack_EgoGift(BattleActionModel action) { }
    public bool IsRetreatedUnit(int instanceID) { return default; }
    public void UpdatePassiveState() { }
    public List<SupportUnitModel> GetSupportUnitModels(UNIT_FACTION faction) { return default; }
    public void ChangeState(UNIT_FACTION faction, Il2CppSystem.Guid guid, int instanceID, bool isOn) { }
    public SupportUnitModel GetSupportUnitModelByPassiveId(UNIT_FACTION faction, int supportPassiveId) { return default; }
    public BattleUnitView GetView(int instanceID) { return default; }
    public BattleUnitViewState GetBattleCharacterState(int instanceID) { return default; }
    public void PlayBatonPassUIForBattleUnitView() { }
    public void OnPauseAliveViewsInTutorial(bool isPause) { }
    public void OnPauseAliveViews(bool isPause) { }
    public void OnStageStart_Model(BATTLE_EVENT_TIMING timing) { }
    public void OnStageStart_View() { }
    public void OnWaveStart(BATTLE_EVENT_TIMING timing) { }
    public void OnWaveEnd(bool hasWave) { }
    public void OnNextWave() { }
    public void RefreshRandomValue() { }
    public void OnSettingIncontrollableUnitTargets() { }
    public List<RetreatData> GetRetreatData(UNIT_FACTION faction) { return default; }
    public void OnRoundStart_Prepare(BATTLE_EVENT_TIMING timing) { }
    public void ReturnToField(RetreatData data, int copyTargetSlotCount, List<OnReleaseStandByOrOnReturnData> batonPassTargetAbilities, BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_Before(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model(BATTLE_EVENT_TIMING timing) { }
    public void SwapSpeedBetweenAllies() { }
    public void OnRoundStart_Model_After(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_After_Event(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_After_Event_Pattern(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_CheckTransformState(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_SaveThisTurnState(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Model_CheckMentalState(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_Enemy_Pick_Skills(bool isAbnormalityBattle) { }
    public void OnRoundStart_Assistant_Pick_Skills() { }
    public void OnRoundStart_Model_AbilitiesRelatedSlotState(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStart_View_AfterChoice() { }
    public void RefreshPosition() { }
    public void SetDisableRefreshPosition(bool value) { }
    public void OnRoundStart_View_Before() { }
    public void OnRoundStart_View_After() { }
    public void OnRoundStart_View() { }
    public void OnCompleteCommand(BATTLE_EVENT_TIMING timing) { }
    public void OnRoundStartAfterChoiceAbility() { }
    public void OnRoundStartBuffAnnouncer() { }
    public void OnRoundEndAbilityTypo() { }
    public void OnBattleStartAbility() { }
    public void OnBattleStart_Model(BATTLE_EVENT_TIMING timing) { }
    public void OnBattleStart_View() { }
    public void OnBattleEnd_Model(BATTLE_EVENT_TIMING timing) { }
    public void OnBattleStart_ViewAfter() { }
    public void OnStageEnd(bool onClear) { }
    public void UpdateViewStateBylog(List<SubBattleLog_State> characterStates, List<SubBattleLog_CharacterInfo> characterInfos, bool isEncounter) { }
    public void UpdateViewState(bool isroundstart = false, bool isRefreshMotion = true) { }
    public void AddFocusingInRoundEnd(ViewFocusInfo info) { }
    public List<BattleUnitModel> GetAliveList(bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public IEnumerable<BattleUnitModel> GetAliveUnitModels(bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitModel> GetAliveUnitIncludeFakeDead(bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitModel> GetAliveUnitIncludeDisappeared(bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitModel> GetAliveUnitIncludeDisappearedOrFakeDead(bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE, bool excludeRetreated = true) { return default; }
    public List<BattleUnitModel> GetAliveUnitIncludeFakeDeadFilterBuff(BUFF_UNIQUE_KEYWORD keyword, bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitModel> GetAliveList(BUFF_UNIQUE_KEYWORD keyword, int activeRound, bool includeAssistance, UNIT_FACTION faction = UNIT_FACTION.NONE) { return default; }
    public List<BattleUnitModel> GetAliveListExceptAbnormalitySelf(UNIT_FACTION faction, bool includeAssistance) { return default; }
    public List<BattleUnitModel> GetAliveListExceptAbnormalityPart(UNIT_FACTION faction, bool includeAssistance) { return default; }
    public List<BattleUnitModel> GetAliveEnemyExceptAbnormalityPart(bool includeAssistance) { return default; }
    public List<BattleUnitModel> GetAliveListExceptSelf(BattleUnitModel self, bool isEnemyOnly, bool includeAssistance) { return default; }
    public BattleUnitModel GetFrontUnit(UNIT_FACTION faction, bool includeAssistance) { return default; }
    public List<BattleUnitModel> GetFrontUnitList(UNIT_FACTION faction, bool includeAssistance, int num) { return default; }
    public List<BattleUnitModel> GetBackUnitList(UNIT_FACTION faction, bool includeAssistance, int num) { return default; }
    public List<BattleUnitModel> GetGeburaSelectableUnitList() { return default; }
    public List<int> GetBackupPlayerIdList() { return default; }
    public List<int> GetSubstitutePlayerIdList() { return default; }
    public BattleUnitView GetRandomAliveAliyCharacterWithNoWeridStatus(out string uniqueVoiceId) { uniqueVoiceId = default; return default; }
    public bool GetGiveBuffUnitsAtOneTurn(BATTLE_EVENT_TIMING timing, out List<BattleUnitModel> battleUnitModels) { battleUnitModels = default; return default; }
    public bool GetGiveBuffUnitsAtOneCoin(BATTLE_EVENT_TIMING timing, out List<BattleUnitModel> battleUnitModels) { battleUnitModels = default; return default; }
    public List<BattleUnitModel_Abnormality> GetAbnormalities(bool includeAssistance, bool OnlyAlive = false) { return default; }
    public void ArrangeTeamPosition(UNIT_FACTION faction) { }
    public void SetTeamPosition(UNIT_FACTION faction) { }
    public void SetTeamPosition(UNIT_FACTION faction, TeamPosition newTeamPosition) { }
    public void SetEnemyTeamPofsition(int positionID) { }
    public void SetPlayerTeamPosition(int positionID) { }
    public TeamPosition GetTeamPosition(UNIT_FACTION faction) { return default; }
    public int GetTeamPositionID(UNIT_FACTION faction, StageModel model, int currWaveIndex) { return default; }
    public TeamPosition GetTeamPositionByID(int posID) { return default; }
    public float GetPositionCameraFocusZ() { return default; }
    public float GetPositionCameraFocusY() { return default; }
    public void DisableView(BattleUnitModel model) { }
    public bool DestroyView(int instanceId) { return default; }
    public void LoadSkillViewEGOWin(string skillName, Il2CppSystem.Action<GameObject> onCompleted) { }
    public void LoadSkillViewEGO(string name, Il2CppSystem.Action<GameObject> onCompleted) { }
    public IEnumerator LoadSkillViewEGORoutine(GameObject egoObj, string formattedName, Il2CppSystem.Action<GameObject> onCompleted) { return default; }
    public GameObject GetSkillViewEGO(string name) { return default; }
    public void SetCurrentSkillViewEGOScript(BattleSkillViewEGOBase skillView) { }
    public BattleSkillViewEGOBase GetCurrentSkillViewEGO() { return default; }
    public IEnumerator DestroyObjWithUnloadUnusedAsset(GameObject obj) { return default; }
    public void BlockOtherView(List<BattleUnitView> updateList, VIEW_TYPE viewType) { }
    public void AddUnit(BattleUnitModel unitModel, int level, int gaksungLevel, Il2CppSystem.Nullable<Vector3> startPoint = null, IBattleSavedState battleSavedData = null) { }
    public void AddAbnormalityPartUnit(BattleUnitModel partModel, BattleUnitModel parentModel) { }
    public void AddToDictionary(BattleUnit bu) { }
    public BattleUnitView CreateBattleUnitView(BattleUnitModel unitModel, int instanceID, int level, int gaksungLevel, Il2CppSystem.Nullable<Vector3> startPoint = null) { return default; }
    public BattleUnitView CreateBattleUnitView_Tutorial(BattleUnitModel unitModel, int instanceID, int level, int gaksungLevel) { return default; }
    public BattleUnitUIManager GetUnitUIManager(int index) { return default; }
    public BattleUnitUIManager GetUnitUIManagerById(int characterId) { return default; }
    public void SetTestCharID(int charID) { }
    public float GetSpeedRatio(int speed) { return default; }
    public bool GetBattleUnitViewInteractorIsActive() { return default; }
    public void SetBattleUnitViewInteractor(bool isOn) { }
    public void SetBattleUnitViewInteractorByUnitId(int unitId, bool isOn) { }
    public UI_SETTING GetBattleUnitViewUpperUIActive() { return default; }
    public void SetBattleUnitViewUpperUIActive(UI_SETTING uiSetting) { }
    public List<BattleUnitModel> GetUnitsByPortraitOrder(UNIT_FACTION faction) { return default; }
    public int CompareBreakedPlayersForPortrait(BattleUnitModel x, BattleUnitModel y) { return default; }
    public List<BattleUnitModel> GetPrevUnitsByPortrait(BattleUnitModel self, int cnt) { return default; }
    public List<BattleUnitModel> GetNextUnitsByPortrait(BattleUnitModel self, int cnt) { return default; }
    public void UpdateAllAbUnitUnLockInformation() { }
    public bool IsSupporterPassiveActive(UNIT_FACTION faction, int id) { return default; }
    public void OnStartCoroutine(IEnumerator method) { }
    public bool IsCrazyActivated(int instanceID) { return default; }
    public bool IsSuicideActivated(int instanceID) { return default; }
    public void AddCrazyRecord(int instanceID) { }
    public void AddSuicideRecord(int instanceID) { }
    public void SetRoundStartDelay(float delay) { }
    public void SetRoundEndDelay(float delay) { }
    public List<BattlerModelLog> GetBattlerModelLog() { return default; }
    public void OnStartRunBattle() { }
    public void OnChangeMpForOther(BattleUnitModel unit, int oldMp, int newMp) { }
    public void OnTakeMpDamageForOther(BattleUnitModel mpDmgUnit, BattleUnitModel attackerOrNull, int value, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BUFF_UNIQUE_KEYWORD buffKeyword, BattleActionModel actionOrNull) { }
    public void OnAfterTryTakeMpHealForOther(BattleUnitModel mpHealUnit, BattleUnitModel healerOrNull, int tryHeal, int resultHeal, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }
    public void KillSwitch() { }
    public void KillObjects() { }
    public void AddKillSwitchObject(GameObject obj) { }
    public void CheckAliveViewStart() { }
    public bool CheckAnyViewAnimatonRunning() { return default; }
    public void OnAddBattleAction(SinActionModel actorAction, SinActionModel targetAction) { }
    public void OnRemoveBattleAction(SinActionModel actorAction) { }
    public void OnCloseWaveStartTypo() { }
    public BattleObjectManager() : base(default(System.IntPtr)) { }
    public bool _OnRoundStartBuffAnnouncer_b__223_0(BuffInfo x) { return default; }
    public bool _OnRoundStartBuffAnnouncer_b__223_1(BuffInfo x) { return default; }
    public bool _OnRoundStartBuffAnnouncer_b__223_4(BuffInfo x) { return default; }
    public bool _OnRoundStartBuffAnnouncer_b__223_5(BuffInfo x) { return default; }
    public int CreateTutorialUnit(int id, int defaultEgoId, int participateOrder, int awakenLevel = 1, int level = 1, params Ego[] egos) { return default; }
    public bool HasSkill(BattleUnitModel model, params int[] skills) { return default; }
    public bool HasSkillIncludeActionID(BattleUnitModel model, params int[] skills) { return default; }
    public List<BattleUnitModel> GetModelListWithException(BattleUnitModel actor, bool includeAlly = true, params BattleUnitModel[] units) { return default; }
    public BattleObjectManager(System.IntPtr pointer) : base(pointer) { }
}

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Battle;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class UnitDataModel : Il2CppSystem.Object
{
    // Nested Classes

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass49_0")]
    public sealed class __c__DisplayClass49_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_unitAttribute;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__MediateSkillData_b__0_Internal_Boolean_SkillStaticData_0;

        public unsafe UnitAttribute unitAttribute { get { return default; } set { } }

        static __c__DisplayClass49_0() { }
        public __c__DisplayClass49_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass49_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _MediateSkillData_b__0(SkillStaticData x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass50_0")]
    public sealed class __c__DisplayClass50_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_id;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__UpdateSkillLevel_b__0_Internal_Boolean_SkillModel_0;

        public unsafe int id { get { return default; } set { } }

        static __c__DisplayClass50_0() { }
        public __c__DisplayClass50_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass50_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _UpdateSkillLevel_b__0(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass56_0")]
    public sealed class __c__DisplayClass56_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_skillID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__HasSkill_b__0_Internal_Boolean_SkillModel_0;

        public unsafe int skillID { get { return default; } set { } }

        static __c__DisplayClass56_0() { }
        public __c__DisplayClass56_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass56_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _HasSkill_b__0(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass69_0")]
    public sealed class __c__DisplayClass69_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_skillID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__AddTemporarySkillByID_b__0_Internal_Boolean_SkillModel_0;

        public unsafe int skillID { get { return default; } set { } }

        static __c__DisplayClass69_0() { }
        public __c__DisplayClass69_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass69_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _AddTemporarySkillByID_b__0(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass70_0")]
    public sealed class __c__DisplayClass70_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_skillID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__AddDefaultSkillByID_b__0_Internal_Boolean_SkillModel_0;

        public unsafe int skillID { get { return default; } set { } }

        static __c__DisplayClass70_0() { }
        public __c__DisplayClass70_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass70_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _AddDefaultSkillByID_b__0(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass84_0")]
    public sealed class __c__DisplayClass84_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_awakeningSkillStaticData;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__SetEgoSkillModel_b__0_Internal_Boolean_SkillModel_0;

        public unsafe SkillStaticData awakeningSkillStaticData { get { return default; } set { } }

        static __c__DisplayClass84_0() { }
        public __c__DisplayClass84_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass84_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _SetEgoSkillModel_b__0(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass84_1")]
    public sealed class __c__DisplayClass84_1 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_corrosionSkillStaticData;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__SetEgoSkillModel_b__1_Internal_Boolean_SkillModel_0;

        public unsafe SkillStaticData corrosionSkillStaticData { get { return default; } set { } }

        static __c__DisplayClass84_1() { }
        public __c__DisplayClass84_1() : base(default(System.IntPtr)) { }
        public __c__DisplayClass84_1(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _SetEgoSkillModel_b__1(SkillModel x) { return default; }
    }

    [ObfuscatedName("UnitDataModel+<>c__DisplayClass85_0")]
    public sealed class __c__DisplayClass85_0 : Il2CppSystem.Object
    {
        private static readonly System.IntPtr NativeFieldInfoPtr_skillID;
        private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSkillModel_b__0_Internal_Boolean_SkillModel_0;
        private static readonly System.IntPtr NativeMethodInfoPtr__GetSkillModel_b__1_Internal_Boolean_SkillModel_0;

        public unsafe int skillID { get { return default; } set { } }

        static __c__DisplayClass85_0() { }
        public __c__DisplayClass85_0() : base(default(System.IntPtr)) { }
        public __c__DisplayClass85_0(System.IntPtr pointer) : base(pointer) { }

        public unsafe bool _GetSkillModel_b__0(SkillModel x) { return default; }
        public unsafe bool _GetSkillModel_b__1(SkillModel x) { return default; }
    }

    // Native Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr__classInfo;
    private static readonly System.IntPtr NativeFieldInfoPtr__OptionData_k__BackingField;
    private static readonly System.IntPtr NativeFieldInfoPtr__name;
    private static readonly System.IntPtr NativeFieldInfoPtr__associationList;
    private static readonly System.IntPtr NativeFieldInfoPtr__unitKeywordList;
    private static readonly System.IntPtr NativeFieldInfoPtr__passiveList;
    private static readonly System.IntPtr NativeFieldInfoPtr__attackSkillList;
    private static readonly System.IntPtr NativeFieldInfoPtr__supporterPassiveList;
    private static readonly System.IntPtr NativeFieldInfoPtr__skillList;
    private static readonly System.IntPtr NativeFieldInfoPtr__initBuffDatas;
    private static readonly System.IntPtr NativeFieldInfoPtr__egoSkillModelList;
    private static readonly System.IntPtr NativeFieldInfoPtr__unitAttributeList;
    private static readonly System.IntPtr NativeFieldInfoPtr__defenseSkillIDList;
    private static readonly System.IntPtr NativeFieldInfoPtr__slotWeightConditionList;
    private static readonly System.IntPtr NativeFieldInfoPtr__def;
    private static readonly System.IntPtr NativeFieldInfoPtr__maxHp;
    private static readonly System.IntPtr NativeFieldInfoPtr__minSpeed;
    private static readonly System.IntPtr NativeFieldInfoPtr__maxSpeed;
    private static readonly System.IntPtr NativeFieldInfoPtr__addCondtionList;
    private static readonly System.IntPtr NativeFieldInfoPtr__minCondtionList;
    private static readonly System.IntPtr NativeFieldInfoPtr__level;
    private static readonly System.IntPtr NativeFieldInfoPtr__syncLevel;
    private static readonly System.IntPtr NativeFieldInfoPtr__CHECK_TARGET;
    private static readonly System.IntPtr NativeFieldInfoPtr__CHECK_TARGET_LIST;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_OptionData_Public_get_UnitInformationOptionData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_ClassInfo_Public_Virtual_New_get_UnitStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_AssociationList_Public_get_List_1_UNIT_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_UnitKeywordList_Public_get_List_1_UNIT_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_PassiveList_Public_get_List_1_PassiveModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SupporterPassiveList_Public_get_List_1_SupporterPassiveModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SkillList_Public_get_List_1_SkillModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_Level_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SyncLevel_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_UnitStaticData_UnitInformationOptionData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitData_Public_Virtual_New_Void_UnitStaticData_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetName_Public_Void_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateName_Public_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_MediateSkillData_Protected_List_1_SkillStaticData_UnitStaticData_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_UpdateSkillLevel_Public_Void_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddPassiveList_Protected_Virtual_New_Void_UnitStaticData_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetInitBuffData_Public_List_1_InitBuff_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillIds_Public_Virtual_New_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPanicSkillOnErode_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GeSpecialDuelRank_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSkillAsDefaultSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasSkillAsDefaultSkillIncludeDefenseSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddPassiveModel_Public_Void_PassiveModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddSkillList_Protected_Virtual_New_Void_List_1_SkillStaticData_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUnitAttributes_Public_List_1_UnitAttribute_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetATKResistByType_Public_ATKResistData_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttributeResistByType_Public_AttributeResistData_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetATKResistValue_Public_RESIST_VALUE_ATK_BEHAVIOUR_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAttrResistValue_Public_RESIST_VALUE_ATTRIBUTE_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetRank_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDefenseIDList_Public_Virtual_New_List_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddDefenseSkillByID_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddTemporarySkillByID_Public_SkillModel_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddDefaultSkillByID_Public_Void_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSlotWeightIds_Public_Virtual_New_List_1_String_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeStaticDataTo_Public_Virtual_New_Void_GenerationData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeTargetType_Public_Void_SKILL_TARGET_TYPE_Il2CppStructArray_1_SKILL_TARGET_TYPE_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeStaticDataTo_Public_Virtual_New_Void_UnitStaticData_Int32_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetPassiveList_Public_Void_List_1_PassiveModel_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsUnlockedPassiveForUI_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_IsPartialUnlockedSkill_Public_Boolean_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_AddUnitKeywordAndAssociationList_Public_Void_List_1_UNIT_KEYWORD_List_1_UNIT_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetUniqueCharacterID_Public_Virtual_New_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetDef_Public_Int32_Int32_byref_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHp_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMinSpeed_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxSpeed_Public_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_SetEgoSkillModel_Public_Void_List_1_BattleEgoModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkillModel_Public_Virtual_New_SkillModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_InitStage_Public_Virtual_New_Void_BattleUnitModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetAddConditionList_Public_List_1_EachMentalConditionInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetMinConditionList_Public_List_1_EachMentalConditionInfo_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_HasMp_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetLowMoraleConditionMp_Public_Nullable_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetPanicConditionMp_Public_Nullable_1_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ShowUnitLevel_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ShowAtkLevel_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ShowDefLevel_Public_Boolean_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ShowHp_Public_Boolean_0;

    // Properties
    public unsafe UnitStaticData _classInfo { get { return default; } set { } }
    public unsafe UnitInformationOptionData _OptionData_k__BackingField { get { return default; } set { } }
    public unsafe string _name { get { return default; } set { } }
    public unsafe List<UNIT_KEYWORD> _associationList { get { return default; } set { } }
    public unsafe List<UNIT_KEYWORD> _unitKeywordList { get { return default; } set { } }
    public unsafe List<PassiveModel> _passiveList { get { return default; } set { } }
    public unsafe List<SkillModel> _attackSkillList { get { return default; } set { } }
    public unsafe List<SupporterPassiveModel> _supporterPassiveList { get { return default; } set { } }
    public unsafe List<SkillModel> _skillList { get { return default; } set { } }
    public unsafe List<InitBuff> _initBuffDatas { get { return default; } set { } }
    public unsafe List<SkillModel> _egoSkillModelList { get { return default; } set { } }
    public unsafe List<UnitAttribute> _unitAttributeList { get { return default; } set { } }
    public unsafe List<int> _defenseSkillIDList { get { return default; } set { } }
    public unsafe List<string> _slotWeightConditionList { get { return default; } set { } }
    public unsafe ObscuredInt _def { get { return default; } set { } }
    public unsafe ObscuredInt _maxHp { get { return default; } set { } }
    public unsafe ObscuredInt _minSpeed { get { return default; } set { } }
    public unsafe ObscuredInt _maxSpeed { get { return default; } set { } }
    public unsafe List<EachMentalConditionInfo> _addCondtionList { get { return default; } set { } }
    public unsafe List<EachMentalConditionInfo> _minCondtionList { get { return default; } set { } }
    public unsafe ObscuredInt _level { get { return default; } set { } }
    public unsafe ObscuredInt _syncLevel { get { return default; } set { } }
    public unsafe ObscuredInt _CHECK_TARGET { get { return default; } set { } }
    public unsafe List<ObscuredInt> _CHECK_TARGET_LIST { get { return default; } set { } }

    public unsafe UnitInformationOptionData OptionData { get { return default; } }
    public unsafe virtual UnitStaticData ClassInfo { get { return default; } }
    public unsafe string Name { get { return default; } }
    public unsafe List<UNIT_KEYWORD> AssociationList { get { return default; } }
    public unsafe List<UNIT_KEYWORD> UnitKeywordList { get { return default; } }
    public unsafe List<PassiveModel> PassiveList { get { return default; } }
    public unsafe List<SupporterPassiveModel> SupporterPassiveList { get { return default; } }
    public unsafe List<SkillModel> SkillList { get { return default; } }
    public unsafe int Level { get { return default; } }
    public unsafe int SyncLevel { get { return default; } }

    // Constructors
    static UnitDataModel() { }
    public UnitDataModel(UnitStaticData data, UnitInformationOptionData optionData) : base(default(System.IntPtr)) { }
    public UnitDataModel(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public unsafe virtual void RandomizeCryptoKey() { }
    public unsafe virtual void InitData(UnitStaticData data, int level, int syncLevel) { }
    public unsafe void SetName(string newName) { }
    public unsafe void UpdateName() { }
    public unsafe List<SkillStaticData> MediateSkillData(UnitStaticData data, int level, int syncLevel) { return default; }
    public unsafe void UpdateSkillLevel(int id, int newSyncLevel) { }
    public unsafe virtual void AddPassiveList(UnitStaticData data, int level, int syncLevel) { }
    public unsafe List<InitBuff> GetInitBuffData() { return default; }
    public unsafe virtual List<int> GetSkillIds() { return default; }
    public unsafe int GetPanicSkillOnErode() { return default; }
    public unsafe int GeSpecialDuelRank() { return default; }
    public unsafe bool HasSkill(int skillID) { return default; }
    public unsafe bool HasSkillAsDefaultSkill(int skillID) { return default; }
    public unsafe bool HasSkillAsDefaultSkillIncludeDefenseSkill(int skillID) { return default; }
    public unsafe void AddPassiveModel(PassiveModel newPassiveModel) { }
    public unsafe virtual void AddSkillList(List<SkillStaticData> skillStaticDataList, int level, int gaksungLevel) { }
    public unsafe List<UnitAttribute> GetUnitAttributes() { return default; }
    public unsafe ATKResistData GetATKResistByType(ATK_BEHAVIOUR type) { return default; }
    public unsafe AttributeResistData GetAttributeResistByType(ATTRIBUTE_TYPE type) { return default; }
    public unsafe RESIST_VALUE GetATKResistValue(ATK_BEHAVIOUR type) { return default; }
    public unsafe RESIST_VALUE GetAttrResistValue(ATTRIBUTE_TYPE type) { return default; }
    public unsafe virtual int GetRank() { return default; }
    public unsafe virtual List<int> GetDefenseIDList() { return default; }
    public unsafe void AddDefenseSkillByID(int skillID) { }
    public unsafe SkillModel AddTemporarySkillByID(int skillID, int forceSyncLevel = -1) { return default; }
    public unsafe void AddDefaultSkillByID(int skillID) { }
    public unsafe virtual List<string> GetSlotWeightIds() { return default; }
    public unsafe virtual void ChangeStaticDataTo(GenerationData newData) { }
    public unsafe void ChangeTargetType(SKILL_TARGET_TYPE type, [Optional] Il2CppStructArray<SKILL_TARGET_TYPE> expections) { }
    public void ChangeTargetType(SKILL_TARGET_TYPE type, params SKILL_TARGET_TYPE[] expections) { }
    public unsafe virtual void ChangeStaticDataTo(UnitStaticData newData, int level = -1, int newSyncLevel = -1) { }
    public unsafe void SetPassiveList(List<PassiveModel> list, bool needClear) { }
    public unsafe bool IsUnlockedPassiveForUI(int passiveId) { return default; }
    public unsafe bool IsPartialUnlockedSkill(int skillId) { return default; }
    public unsafe void AddUnitKeywordAndAssociationList(List<UNIT_KEYWORD> unitKeywordList, List<UNIT_KEYWORD> associationList) { }
    public unsafe virtual int GetUniqueCharacterID() { return default; }
    public unsafe int GetDef(int level, out int correction) { correction = default; return default; }
    public unsafe int GetMaxHp() { return default; }
    public unsafe int GetMinSpeed() { return default; }
    public unsafe int GetMaxSpeed() { return default; }
    public unsafe void SetEgoSkillModel(List<BattleEgoModel> battleEgoModel) { }
    public unsafe virtual SkillModel GetSkillModel(int skillID) { return default; }
    public unsafe virtual void InitStage(BattleUnitModel unit) { }
    public unsafe List<EachMentalConditionInfo> GetAddConditionList() { return default; }
    public unsafe List<EachMentalConditionInfo> GetMinConditionList() { return default; }
    public unsafe bool HasMp() { return default; }
    public unsafe Il2CppSystem.Nullable<int> GetLowMoraleConditionMp() { return default; }
    public unsafe Il2CppSystem.Nullable<int> GetPanicConditionMp() { return default; }
    public unsafe bool ShowUnitLevel() { return default; }
    public unsafe bool ShowAtkLevel() { return default; }
    public unsafe bool ShowDefLevel() { return default; }
    public unsafe bool ShowHp() { return default; }
}

using System;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

[System.Serializable]
public class UnitAttribute : Il2CppSystem.Object
{
    // Native Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr_number;
    private static readonly System.IntPtr NativeFieldInfoPtr__securedNumber;
    private static readonly System.IntPtr NativeFieldInfoPtr_skillId;
    private static readonly System.IntPtr NativeFieldInfoPtr__securedSkillId;
    private static readonly System.IntPtr NativeFieldInfoPtr__isInitialized;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_Number_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_get_SkillId_Public_get_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_GetSkill_Public_SkillStaticData_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Properties
    public unsafe int number { get { return default; } set { } }
    public unsafe ObscuredInt _securedNumber { get { return default; } set { } }
    public unsafe int skillId { get { return default; } set { } }
    public unsafe ObscuredInt _securedSkillId { get { return default; } set { } }
    public unsafe ObscuredBool _isInitialized { get { return default; } set { } }
    public unsafe int Number { get { return default; } }
    public unsafe int SkillId { get { return default; } }

    // Constructors
    static UnitAttribute() { }
    public unsafe UnitAttribute() : base(default(System.IntPtr)) { }
    public UnitAttribute(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public unsafe virtual void OnBeforeSerialize() { }
    public unsafe virtual void OnAfterDeserialize() { }
    public unsafe virtual void RandomizeCryptoKey() { }
    public unsafe SkillStaticData GetSkill() { return default; }
}

using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class MentalCondition : Il2CppSystem.Object
{
    // Native Field Pointers
    private static readonly System.IntPtr NativeFieldInfoPtr__info;
    private static readonly System.IntPtr NativeFieldInfoPtr__correctionValue;

    // Native Method Pointers
    private static readonly System.IntPtr NativeMethodInfoPtr_get__keyword_Protected_Abstract_Virtual_New_get_BASE_MENTAL_CONDITION_0;
    private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_EachMentalConditionInfo_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_ChangeMp_Public_Void_BASE_MENTAL_CONDITION_Int32_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundStart_After_Event_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnWinDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnLoseDuel_Public_Virtual_New_Void_BattleActionModel_BattleActionModel_Int32_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnSucceedAttack_Public_Virtual_New_Void_BattleActionModel_CoinModel_BattleUnitModel_Int32_Int32_Boolean_Nullable_1_Boolean_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEnemyBrokenByAttacker_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttack_Public_Virtual_New_Void_BattleActionModel_Nullable_1_Boolean_Int32_Int32_BATTLE_EVENT_TIMING_BattleLog_Duel_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnEndAttackPart_Public_Virtual_New_Void_BattleUnitModel_Abnormality_Part_BattleActionModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnKillTarget_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnKillTargetByOtherAlly_Public_Virtual_New_Void_BattleUnitModel_BattleActionModel_BattleUnitModel_DAMAGE_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnDieOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnBreakForcelyOtherUnit_Public_Virtual_New_Void_BattleUnitModel_BattleUnitModel_BattleUnitModel_ABILITY_SOURCE_TYPE_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnTakeAttackDamage_Public_Virtual_New_Void_BattleUnitModel_Int32_Int32_BATTLE_EVENT_TIMING_DAMAGE_SOURCE_TYPE_BattleUnitModel_BattleActionModel_List_1_BattleUnitModel_BUFF_UNIQUE_KEYWORD_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnRoundEnd_Public_Virtual_New_Void_BattleUnitModel_BATTLE_EVENT_TIMING_0;
    private static readonly System.IntPtr NativeMethodInfoPtr_OnStartTurn_BeforeLog_Public_Virtual_New_Void_BattleActionModel_Boolean_BATTLE_EVENT_TIMING_0;

    // Properties
    public unsafe EachMentalConditionInfo _info
    {
        get { return default; }
        set { }
    }

    public unsafe int _correctionValue
    {
        get { return default; }
        set { }
    }

    public unsafe virtual BASE_MENTAL_CONDITION _keyword
    {
        [CallerCount(0)]
        get { return default; }
    }

    // Constructors
    static MentalCondition() { }

    [CallerCount(62)]
    public unsafe MentalCondition(EachMentalConditionInfo info, int correctionValue) : base(default(System.IntPtr)) { }

    public MentalCondition(System.IntPtr pointer) : base(pointer) { }

    // Methods
    [CallerCount(24)]
    public unsafe void ChangeMp(BASE_MENTAL_CONDITION keyword, int mpAmount, BattleUnitModel unit, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnRoundStart_After_Event(BattleUnitModel unit, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnStartDuel(BattleActionModel ownerAction, BattleActionModel opponentAction) { }

    [CallerCount(0)]
    public unsafe virtual void OnWinDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, int parryingCount) { }

    [CallerCount(0)]
    public unsafe virtual void OnLoseDuel(BattleActionModel ownerAction, BattleActionModel opponentAction, int parryingCount) { }

    [CallerCount(0)]
    public unsafe virtual void OnSucceedAttack(BattleActionModel action, CoinModel coin, BattleUnitModel target, int finalDmg, int realDmg, bool isCritical, Il2CppSystem.Nullable<bool> isWinDuel, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnEnemyBrokenByAttacker(BattleUnitModel attakcer, BattleUnitModel breaked, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnEndAttack(BattleActionModel action, Il2CppSystem.Nullable<bool> isWinDuel, int accumulatedDmg, int accumulatedHpDmg, BATTLE_EVENT_TIMING timing, BattleLog_Duel duelLog = null) { }

    [CallerCount(0)]
    public unsafe virtual void OnEndAttackPart(BattleUnitModel_Abnormality_Part part, BattleActionModel action, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnKillTarget(BattleUnitModel actor, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnKillTargetByOtherAlly(BattleUnitModel unit, BattleActionModel actionOrNull, BattleUnitModel target, DAMAGE_SOURCE_TYPE dmgSrcType, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnDieOtherUnit(BattleUnitModel unit, BattleUnitModel killer, BattleUnitModel deadUnit, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnBreakForcelyOtherUnit(BattleUnitModel unit, BattleUnitModel attackerOrNull, BattleUnitModel breaked, ABILITY_SOURCE_TYPE srcType, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnTakeAttackDamage(BattleUnitModel unit, int finalDamage, int hpDamage, BATTLE_EVENT_TIMING timing, DAMAGE_SOURCE_TYPE sourceType, BattleUnitModel attackerOrNull = null, BattleActionModel actionOrNull = null, List<BattleUnitModel> relatedUnitsOrNull = null, BUFF_UNIQUE_KEYWORD keyword = BUFF_UNIQUE_KEYWORD.None) { }

    [CallerCount(0)]
    public unsafe virtual void OnRoundEnd(BattleUnitModel unit, BATTLE_EVENT_TIMING timing) { }

    [CallerCount(0)]
    public unsafe virtual void OnStartTurn_BeforeLog(BattleActionModel action, bool isDuelExpected, BATTLE_EVENT_TIMING timing) { }
}

using System;
using System.Collections.Generic;
using Battle.Effect;
using Battle.Stage;
using Dungeon;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using LimbusCompany.StaticDataLibs;
using MainUI;
using SD.Skin;
using SimpleJSON;
using SkinSystem;
using StaticData.Story;
using StorySystem;
using Utils;

public class StaticDataManager : Singleton<StaticDataManager>
{
    // Native Field Pointers
    private static readonly IntPtr NativeFieldInfoPtr__BuffByFormationStaticDataList_k__BackingField;
    private static readonly IntPtr NativeFieldInfoPtr__common;
    private static readonly IntPtr NativeFieldInfoPtr__seasonInfoList;
    private static readonly IntPtr NativeFieldInfoPtr__characterList;
    private static readonly IntPtr NativeFieldInfoPtr__itemList;
    private static readonly IntPtr NativeFieldInfoPtr__skillList;
    private static readonly IntPtr NativeFieldInfoPtr__growthRewardList;
    private static readonly IntPtr NativeFieldInfoPtr__passiveList;
    private static readonly IntPtr NativeFieldInfoPtr__factionBuffList;
    private static readonly IntPtr NativeFieldInfoPtr__buffList;
    private static readonly IntPtr NativeFieldInfoPtr__doubleBuffList;
    private static readonly IntPtr NativeFieldInfoPtr__personalityPassiveList;
    private static readonly IntPtr NativeFieldInfoPtr__egoList;
    private static readonly IntPtr NativeFieldInfoPtr__egoEmptyList;
    private static readonly IntPtr NativeFieldInfoPtr__storydungeon_egoGiftList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonEgoGiftList;
    private static readonly IntPtr NativeFieldInfoPtr__teamPositionList;
    private static readonly IntPtr NativeFieldInfoPtr__personalityList;
    private static readonly IntPtr NativeFieldInfoPtr__skinStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__enemyUnitList;
    private static readonly IntPtr NativeFieldInfoPtr__assistantUnitList;
    private static readonly IntPtr NativeFieldInfoPtr__danteAbilityList;
    private static readonly IntPtr NativeFieldInfoPtr__abnormalityPartList;
    private static readonly IntPtr NativeFieldInfoPtr__abnormalityUnitList;
    private static readonly IntPtr NativeFieldInfoPtr__abnormalityPartStatusUIStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__conditionDataList;
    private static readonly IntPtr NativeFieldInfoPtr__projectGsStaticStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__projectGsCombosStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__projectGsLessonsStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__projectGsSchedulesStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__abnormalityEventStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__choiceEventLocalizeCheckList;
    private static readonly IntPtr NativeFieldInfoPtr__partList;
    private static readonly IntPtr NativeFieldInfoPtr__subchapterDetailStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__storyBattleStageList;
    private static readonly IntPtr NativeFieldInfoPtr__dungeonBattleStageList;
    private static readonly IntPtr NativeFieldInfoPtr__abBattleStageList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonBattleStageList;
    private static readonly IntPtr NativeFieldInfoPtr__bossRaidBattleStageList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonInfoList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonEncounterInfoList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonGlobalEncounterInfoList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonGenerateNodePoolStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrordungeonEgoGiftDropPoolStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonEventAcquirableEgoGiftStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonStartBuffStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonCostPerBattleDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonThemeFloorStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonCommon;
    private static readonly IntPtr NativeFieldInfoPtr__hellsChickenEventStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__eventList;
    private static readonly IntPtr NativeFieldInfoPtr__storyList;
    private static readonly IntPtr NativeFieldInfoPtr__storyConfigList;
    private static readonly IntPtr NativeFieldInfoPtr__dungeonList;
    private static readonly IntPtr NativeFieldInfoPtr__stageNodeRewardList;
    private static readonly IntPtr NativeFieldInfoPtr__mainStageMapSettingList;
    private static readonly IntPtr NativeFieldInfoPtr__vendingMachineList;
    private static readonly IntPtr NativeFieldInfoPtr__battlePassList;
    private static readonly IntPtr NativeFieldInfoPtr__gachaList;
    private static readonly IntPtr NativeFieldInfoPtr__chanceList;
    private static readonly IntPtr NativeFieldInfoPtr__localizedBannerList;
    private static readonly IntPtr NativeFieldInfoPtr__uiColorList;
    private static readonly IntPtr NativeFieldInfoPtr__dungeonMapList;
    private static readonly IntPtr NativeFieldInfoPtr__storyDungeonMapIllustStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__storyDungeonMapTextStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__dungeonEventList;
    private static readonly IntPtr NativeFieldInfoPtr__mainStoryTheaterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__personalityStoryTheaterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorWorldStoryTheaterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__otherStoryTheaterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__dantesNoteStoryTheaterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__dantesNoteDetailInfoDataList;
    private static readonly IntPtr NativeFieldInfoPtr__announcerStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__unequippableAnnouncerDataList;
    private static readonly IntPtr NativeFieldInfoPtr__restrictParticipationDataList;
    private static readonly IntPtr NativeFieldInfoPtr__battleResultHint;
    private static readonly IntPtr NativeFieldInfoPtr__restrictParticipationInDungeonDataList;
    private static readonly IntPtr NativeFieldInfoPtr__iapPriceTierStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__iapProductStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__igProductStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__paidShopUIDataList;
    private static readonly IntPtr NativeFieldInfoPtr__returnPolicyTableDataList;
    private static readonly IntPtr NativeFieldInfoPtr__guideUIStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonRentalFormation;
    private static readonly IntPtr NativeFieldInfoPtr__greetingSentenceStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__greetingWordStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userBannerConfigurationDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userBannerStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userticketConfigurationDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userTicketLStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userTicketRStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__userTicketEGOBGDataList;
    private static readonly IntPtr NativeFieldInfoPtr__battleCutSceneDataList;
    private static readonly IntPtr NativeFieldInfoPtr__unitInfoPersonalityPivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__unitInfoEgoPivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__vendingMachinePersonalityPivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__battleResultPersonalityPivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__storyTheaterPersonalityPivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__skinMainImagePivotDataList;
    private static readonly IntPtr NativeFieldInfoPtr__gachaCGPanningDataList;
    private static readonly IntPtr NativeFieldInfoPtr__gacksungCGPanningDataList;
    private static readonly IntPtr NativeFieldInfoPtr__stageProgressRewardDataList;
    private static readonly IntPtr NativeFieldInfoPtr__creditsDataList;
    private static readonly IntPtr NativeFieldInfoPtr__dateDataList;
    private static readonly IntPtr NativeFieldInfoPtr__threadDungeonDataList;
    private static readonly IntPtr NativeFieldInfoPtr__threadDungeonBattleList;
    private static readonly IntPtr NativeFieldInfoPtr__expDungeonDataList;
    private static readonly IntPtr NativeFieldInfoPtr__expDungeonBattleList;
    private static readonly IntPtr NativeFieldInfoPtr__bossRaidDataList;
    private static readonly IntPtr NativeFieldInfoPtr__railwayDungeonDataList;
    private static readonly IntPtr NativeFieldInfoPtr__RailwayDungeonBuffDataList_k__BackingField;
    private static readonly IntPtr NativeFieldInfoPtr__railwayDungeonBattleList;
    private static readonly IntPtr NativeFieldInfoPtr__rewardDungeonStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__dungeonCommonData;
    private static readonly IntPtr NativeFieldInfoPtr__attendanceRewardList;
    private static readonly IntPtr NativeFieldInfoPtr__mainEventStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__dailyLoginEventStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__openStoryByDateStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__controlCodeStaticData;
    private static readonly IntPtr NativeFieldInfoPtr__shortcutKeyStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__newlyUpdatedContentStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__uiExcutionPriorityStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__storyAutoModelChangeStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__eventMissionStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__missionStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__missionConditionStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__scenarioAssetDataList;
    private static readonly IntPtr NativeFieldInfoPtr__stageQuestStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__seasonFilterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__etcFilterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__levelNumberAdjustmentDataList;
    private static readonly IntPtr NativeFieldInfoPtr__loadingCgExceptionDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonBattleRewardDataList;
    private static readonly IntPtr NativeFieldInfoPtr__personalityVoiceStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__battleQliphothUIDataList;
    private static readonly IntPtr NativeFieldInfoPtr__battleOrdealUIDataList;
    private static readonly IntPtr NativeFieldInfoPtr__useKillCountExtraStageDataList;
    private static readonly IntPtr NativeFieldInfoPtr__levelNumberAdjustValueDataList;
    private static readonly IntPtr NativeFieldInfoPtr__rentalPersonalityListStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__observationEgoGiftStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__mirrorDungeonConstraintStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__continueStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__serverErrorCodeStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__skillMotionStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__skinMasterDataList;
    private static readonly IntPtr NativeFieldInfoPtr__unlockCodeAffectedPersonalitiesDataList;
    private static readonly IntPtr NativeFieldInfoPtr__fixedBgmStaticDataList;
    private static readonly IntPtr NativeFieldInfoPtr__EffectDataList_k__BackingField;
    private static readonly IntPtr NativeFieldInfoPtr__LobbyBGM_k__BackingField;
    private static readonly IntPtr NativeFieldInfoPtr__characterDataMediator;
    private static readonly IntPtr NativeFieldInfoPtr__skillDataMediator;
    private static readonly IntPtr NativeFieldInfoPtr__egoGiftDataMediator;
    private static readonly IntPtr NativeFieldInfoPtr_STATIC_DATA_INFO_LABEL;
    private static readonly IntPtr NativeFieldInfoPtr_STATIC_DATA_INFO_ID;
    private static readonly IntPtr NativeFieldInfoPtr__isDataLoaded;
    private static readonly IntPtr NativeFieldInfoPtr__categoryBuffList;

    // Native Method Pointers
    private static readonly IntPtr NativeMethodInfoPtr_get_Common_Public_get_CommonStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SeasonInfoList_Public_get_SeasonInfoStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_CharacterList_Public_get_CharacterStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ItemList_Public_get_ItemStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SkillList_Public_get_SkillStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PassiveList_Public_get_PassiveStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BuffList_Public_get_BuffStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DoubleBuffList_Public_get_DoubleStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_FactionBuffList_Public_get_FactionBuffStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PersonalityPassiveList_Public_get_PersonalityPassiveStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EgoList_Public_get_EgoStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EgoEmptyList_Public_get_EgoStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonEgoGiftList_Public_get_EGOGiftStaticDataList_MirrorDungeon_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PersonalityStaticDataList_Public_get_PersonalityStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EnemyUnitList_Public_get_EnemyStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetProjectGSStaticData_Public_ProjectGSStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetProjectGSCombosDataList_Public_ProjectGSCombosStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetProjectGSLessonsDataList_Public_ProjectGSLessonsStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetProjectGSSchedulesDataList_Public_ProjectGSSchedulesStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AssistantUnitList_Public_get_AssistantStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DanteAbilityList_Public_get_DanteAbilityStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SkinStaticDataList_Public_get_SkinStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AbnormalityPartList_Public_get_AbnormalityPartStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AbnormalityUnitList_Public_get_AbnormalityStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ChoiceEventStaticDataList_Public_get_ChoiceEventStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ChoiceEventLocalizeCheckList_Public_get_ChoiceEventLocalizeCheckStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_partList_Public_get_PartStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SubchapterDetailStaticDataList_Public_get_SubchapterDetailStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_abBattleStageList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_dungeonBattleStageList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_mirrorDungeonBattleStageList_Public_get_StageStaticDataList_MirrorDungeon_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_storyBattleStageList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryList_Public_get_StoryStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryConfigList_Public_get_StoryConfigStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DungeonList_Public_get_DungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StageNodeRewardList_Public_get_StageNodeRewardStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MainStageMapSettingList_Public_get_MainStageMapSettingStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GachaList_Public_get_GachaStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ConditionDataList_Public_get_RequireConditionDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ChanceList_Public_get_ChanceStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_VendingMachineList_Public_get_VendingMachineStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattlePassStaticDataList_Public_get_BattlePassStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MainStoryTheaterDataList_Public_get_MainStoryTheaterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PersonalityStoryTheaterDataList_Public_get_PersonalityStoryTheaterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorWorldStoryDataList_Public_get_MirrorWorldStoryTheaterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_OtherStoryTheaterDataList_Public_get_OtherStoryTheaterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DantesNoteStoryTheaterDataList_Public_get_DantesNoteStoryTheaterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DantesNoteDetailInfoDataList_Public_get_DantesNoteDetailInfoDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RestrictParticipationDataList_Public_get_RestrictParticipationStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattleResultHint_Public_get_BattleResultHintStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RestrictParticipationInDungeonDataList_Public_get_RestrictParticipationInDungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_LocalizedBannerList_Public_get_LocalizedBannerDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UIColorList_Public_get_UIColorStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DungeonMapList_Public_get_DungeonMapStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryDungeonMapIllustStaticData_Public_get_StoryDungeonMapIllustStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryDungeonMapTextStaticDataList_Public_get_StoryDungeonMapTextStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DungeonEventList_Public_get_DungeonEventStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_TeamPositionList_Public_get_TeamPositionDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AnnouncerStaticDataList_Public_get_AnnouncerStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UnequippableAnnouncerDataList_Public_get_AnnouncerStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_IAPPriceTierStaticDataList_Public_get_IAPPriceTierStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_IAPProductStaticDataList_Public_get_IAPProductStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_IGProductStaticDataList_Public_get_IGProductStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PaidShopUIDataList_Public_get_PaidShopUIDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ReturnPolicyTableDataList_Public_get_ReturnPolicyTableDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GuideUIStaticDataList_Public_get_GuideUIStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetMirrorDungeonRentalFormation_Public_MirrorDungeonRentalFormationStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GreetingSentenceStaticDataList_Public_get_GreetingSentenceStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GreetingWordStaticDataList_Public_get_GreetingWordStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserBannerConfigurationDataList_Public_get_UserBannerConfigurationDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserBannerStaticDataList_Public_get_UserBannerStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserTicketConfigurationDataList_Public_get_UserTicketConfigurationDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserTicketLStaticDataList_Public_get_UserTicketLStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserTicketRStaticDataList_Public_get_UserTicketRStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UserTicketEGOBGStaticDataList_Public_get_UserTicketEGOBGStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattleCutSceneDataList_Public_get_BattleCutSceneStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UnitInfoPersonalityPivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UnitInfoEgoPivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_VendingMachinePersonalityPivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattleResultPersonalityPivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryTheaterPersonalityPivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SkinMainImagePivotDataList_Public_get_IllustPivotStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AbnormalityPartStatusDataList_Public_get_AbnormalityPartStatusUIStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GachaCGPanningDataList_Public_get_GachaCGPanningStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GacksungCGPanningDataList_Public_get_GachaCGPanningStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StageProgressRewardDataList_Public_get_StageProgressRewardStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_CreditsDataList_Public_get_CreditsDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_GrowthRewardList_Public_get_GrowthRewardStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DateDataList_Public_get_DateStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_AttendanceRewardList_Public_get_AttendanceRewardsByPartDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MainEventStaticDataList_Public_get_MainEventStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DailyLoginEventStaticData_Public_get_DailyLoginEventStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_OpenStoryByDateStaticData_Public_get_OpenStoryByDateStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ControlCodeStaticData_Public_get_ControlCodeStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ShortcutKeyStaticDataList_Public_get_ShortcutKeyStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_NewlyUpdatedContentStaticDataList_Public_get_NewlyUpdatedContentStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UIExcutionPriorityStaticDataList_Public_get_UIExcutionPriorityStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EventMissionStaticDataList_Public_get_EventMissionStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MissionStaticDataList_Public_get_MissionStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MissionConditionStaticDataList_Public_get_MissionConditionStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ScenarioAssetDataList_Public_get_ScenarioAssetDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StageQuestStaticDataList_Public_get_StageQuestStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SeasonFilterDataList_Public_get_SeasonFilterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EtcFilterDataList_Public_get_EtcFilterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_LevelNumberAdjustDataList_Public_get_LevelNumberAdjustmentDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_LoadingCgExceptionDataList_Public_get_LoadingCgExceptionDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonBattleRewardDataList_Public_get_MirrorDungeonBattleRewardStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_StoryAutoModelChangeStaticDataList_Public_get_StoryAutoModelChangeStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_PersonalityVoiceStaticDataList_Public_get_PersonalityVoiceStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BuffByFormationStaticDataList_Public_get_BuffByFormationStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_set_BuffByFormationStaticDataList_Private_set_Void_BuffByFormationStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattleQliphothUIDataList_Public_get_BattleQliphothUIDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BattleOrdealUIDataList_Public_get_BattleOrdealUIDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UseKillCountExtraStageDataList_Public_get_UseKillCountExtraStageDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_LevelNumberAdjustValueDataList_Public_get_LevelNumberAdjustmentValueDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RentalPersonalityListStaticDataList_Public_get_RentalPersonalityListStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ObservationEgoGiftStaticDataList_Public_get_MirrorDungeonObservationEgoGiftStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonConstraintStaticDataList_Public_get_MirrorDungeonConstraintStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ContinueStaticDataList_Public_get_ContinueStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ServerErrorCodeStaticDataList_Public_get_ServerErrorCodeStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SkinMasterDataList_Public_get_SkinMasterDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_UnlockCodeAffectedPersonalitiesDataList_Public_get_UnlockCodeAffectedPersonalitiesDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_FixedBgmStaticDataList_Public_get_FixedBgmStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BossRaidBattleStageList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonInfoList_Public_get_MirrorDungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonEncounterInfoList_Public_get_MirrorDungeonEncounterInfoStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonGlobalEncounterInfoList_Public_get_MirrorDungeonGlobalEncounterInfoStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_mirrorDungeonGenerateNodePoolStaticDataList_Public_get_MirrorDungeonGenerateNodePoolStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrordungeonEgoGiftDropPoolStaticDataList_Public_get_MirrorDungeonEgoGiftDropPoolStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonEventAcquirableEgoGiftStaticDataList_Public_get_MirrorDungeonEventAcquirableEgoGiftsStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonStartBuffStaticDataList_Public_get_MirrorDungeonStartBuffStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonCostPerBattleDataList_Public_get_MirrorDungeonCostPerBattleStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetMirrorDungeonThemeFloorStaticDataList_Public_MirrorDungeonThemeFloorStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_MirrorDungeonCommon_Public_get_MirrorDungeonCommonStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_HellsChickenEventStaticData_Public_get_HellsChickenEventStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EventList_Public_get_EventStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ThreadDungeonDataList_Public_get_ThreadDungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ThreadDungeonBattleList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ExpDungeonDataList_Public_get_ExpDungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_ExpDungeonBattleList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_BossRaidDataList_Public_get_BossRaidStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RailwayDungeonDataList_Public_get_RailwayDungeonStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RailwayDungeonBuffDataList_Public_get_RailwayDungeonBuffStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_set_RailwayDungeonBuffDataList_Private_set_Void_RailwayDungeonBuffStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RailwayDungeonBattleList_Public_get_StageStaticDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_RewardDungeonStaticData_Public_get_RewardDungeonStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_DungeonCommonData_Public_get_DungeonCommonStaticData_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EffectDataList_Public_get_EffectDataList_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_LobbyBGM_Public_get_LobbyBGMStaticDataSet_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_CharacterDataMediator_Public_get_CharacterDataMediator_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_SkillDataMediator_Public_get_SkillDataMediator_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_EgoGiftDataMediator_Public_get_EgoGiftDataMediator_0;
    private static readonly IntPtr NativeMethodInfoPtr_get_IsDataLoaded_Public_get_Boolean_0;
    private static readonly IntPtr NativeMethodInfoPtr_LoadStaticData_Public_Void_0;
    private static readonly IntPtr NativeMethodInfoPtr_ReturnLoaded_Public_Void_0;
    private static readonly IntPtr NativeMethodInfoPtr_LoadAllStaticDataForTest_Public_Void_HashSet_1_String_0;
    private static readonly IntPtr NativeMethodInfoPtr_LoadIStaticDataLoader_Public_Void_IStaticDataLoader_0;
    private static readonly IntPtr NativeMethodInfoPtr_LoadStaticDataFromJsonFile_Private_Void_String_List_1_JSONNode_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetBuffData_Public_BuffStaticData_String_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetDataListByCategoryKeyword_Public_List_1_BuffStaticData_BUFF_CATEGORY_KEYWORD_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetDungeonStage_Public_StageStaticData_Int32_Boolean_DUNGEON_TYPES_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetDungeonStage_Public_StageStaticData_Int32_Boolean_ENTER_STAGE_TYPE_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetStage_Public_StageStaticData_Int32_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetConsumedStaminaAsEnkephalin_Public_Int32_Int32_STAGEMAP_STAGENODE_TYPE_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetEgoGift_Public_EGOGiftStaticData_Int32_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetMirrorEgoGift_Public_EGOGiftStaticData_MirrorDungeon_Int32_0;
    private static readonly IntPtr NativeMethodInfoPtr_GetMirrorDungeonCostCalculator_Public_MirrorDungeonBattleCostCalculator_Int32_Int32_Boolean_0;
    private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_Int32_0;
    private static readonly IntPtr NativeMethodInfoPtr_ReleaseSingletonForUnityEditor_Public_Void_0;
    private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

    // Backing Properties
    public unsafe BuffByFormationStaticDataList _BuffByFormationStaticDataList_k__BackingField { get; set; }
    public unsafe CommonStaticData _common { get; set; }
    public unsafe SeasonInfoStaticDataList _seasonInfoList { get; set; }
    public unsafe CharacterStaticDataList _characterList { get; set; }
    public unsafe ItemStaticDataList _itemList { get; set; }
    public unsafe SkillStaticDataList _skillList { get; set; }
    public unsafe GrowthRewardStaticDataList _growthRewardList { get; set; }
    public unsafe PassiveStaticDataList _passiveList { get; set; }
    public unsafe FactionBuffStaticDataList _factionBuffList { get; set; }
    public unsafe BuffStaticDataList _buffList { get; set; }
    public unsafe DoubleStaticDataList _doubleBuffList { get; set; }
    public unsafe PersonalityPassiveStaticDataList _personalityPassiveList { get; set; }
    public unsafe EgoStaticDataList _egoList { get; set; }
    public unsafe EgoStaticDataList _egoEmptyList { get; set; }
    public unsafe EGOGiftStaticDataList _storydungeon_egoGiftList { get; set; }
    public unsafe EGOGiftStaticDataList_MirrorDungeon _mirrorDungeonEgoGiftList { get; set; }
    public unsafe TeamPositionDataList _teamPositionList { get; set; }
    public unsafe PersonalityStaticDataList _personalityList { get; set; }
    public unsafe SkinStaticDataList _skinStaticDataList { get; set; }
    public unsafe EnemyStaticDataList _enemyUnitList { get; set; }
    public unsafe AssistantStaticDataList _assistantUnitList { get; set; }
    public unsafe DanteAbilityStaticDataList _danteAbilityList { get; set; }
    public unsafe AbnormalityPartStaticDataList _abnormalityPartList { get; set; }
    public unsafe AbnormalityStaticDataList _abnormalityUnitList { get; set; }
    public unsafe AbnormalityPartStatusUIStaticDataList _abnormalityPartStatusUIStaticDataList { get; set; }
    public unsafe RequireConditionDataList _conditionDataList { get; set; }
    public unsafe ProjectGSStaticDataContainer _projectGsStaticStaticData { get; set; }
    public unsafe ProjectGSCombosStaticDataList _projectGsCombosStaticDataList { get; set; }
    public unsafe ProjectGSLessonsStaticDataList _projectGsLessonsStaticDataList { get; set; }
    public unsafe ProjectGSSchedulesStaticDataList _projectGsSchedulesStaticDataList { get; set; }
    public unsafe ChoiceEventStaticDataList _abnormalityEventStaticDataList { get; set; }
    public unsafe ChoiceEventLocalizeCheckStaticDataList _choiceEventLocalizeCheckList { get; set; }
    public unsafe PartStaticDataList _partList { get; set; }
    public unsafe SubchapterDetailStaticDataList _subchapterDetailStaticDataList { get; set; }
    public unsafe StageStaticDataList _storyBattleStageList { get; set; }
    public unsafe StageStaticDataList _dungeonBattleStageList { get; set; }
    public unsafe StageStaticDataList _abBattleStageList { get; set; }
    public unsafe StageStaticDataList_MirrorDungeon _mirrorDungeonBattleStageList { get; set; }
    public unsafe StageStaticDataList _bossRaidBattleStageList { get; set; }
    public unsafe MirrorDungeonStaticDataList _mirrorDungeonInfoList { get; set; }
    public unsafe MirrorDungeonEncounterInfoStaticDataList _mirrorDungeonEncounterInfoList { get; set; }
    public unsafe MirrorDungeonGlobalEncounterInfoStaticDataList _mirrorDungeonGlobalEncounterInfoList { get; set; }
    public unsafe MirrorDungeonGenerateNodePoolStaticDataList _mirrorDungeonGenerateNodePoolStaticDataList { get; set; }
    public unsafe MirrorDungeonEgoGiftDropPoolStaticDataList _mirrordungeonEgoGiftDropPoolStaticDataList { get; set; }
    public unsafe MirrorDungeonEventAcquirableEgoGiftsStaticDataList _mirrorDungeonEventAcquirableEgoGiftStaticDataList { get; set; }
    public unsafe MirrorDungeonStartBuffStaticDataList _mirrorDungeonStartBuffStaticDataList { get; set; }
    public unsafe MirrorDungeonCostPerBattleStaticDataList _mirrorDungeonCostPerBattleDataList { get; set; }
    public unsafe MirrorDungeonThemeFloorStaticDataList _mirrorDungeonThemeFloorStaticDataList { get; set; }
    public unsafe MirrorDungeonCommonStaticData _mirrorDungeonCommon { get; set; }
    public unsafe HellsChickenEventStaticData _hellsChickenEventStaticData { get; set; }
    public unsafe EventStaticDataList _eventList { get; set; }
    public unsafe StoryStaticDataList _storyList { get; set; }
    public unsafe StoryConfigStaticDataList _storyConfigList { get; set; }
    public unsafe DungeonStaticDataList _dungeonList { get; set; }
    public unsafe StageNodeRewardStaticDataList _stageNodeRewardList { get; set; }
    public unsafe MainStageMapSettingStaticDataList _mainStageMapSettingList { get; set; }
    public unsafe VendingMachineStaticDataList _vendingMachineList { get; set; }
    public unsafe BattlePassStaticDataList _battlePassList { get; set; }
    public unsafe GachaStaticDataList _gachaList { get; set; }
    public unsafe ChanceStaticDataList _chanceList { get; set; }
    public unsafe LocalizedBannerDataList _localizedBannerList { get; set; }
    public unsafe UIColorStaticDataList _uiColorList { get; set; }
    public unsafe DungeonMapStaticDataList _dungeonMapList { get; set; }
    public unsafe StoryDungeonMapIllustStaticDataList _storyDungeonMapIllustStaticData { get; set; }
    public unsafe StoryDungeonMapTextStaticDataList _storyDungeonMapTextStaticDataList { get; set; }
    public unsafe DungeonEventStaticDataList _dungeonEventList { get; set; }
    public unsafe MainStoryTheaterDataList _mainStoryTheaterDataList { get; set; }
    public unsafe PersonalityStoryTheaterDataList _personalityStoryTheaterDataList { get; set; }
    public unsafe MirrorWorldStoryTheaterDataList _mirrorWorldStoryTheaterDataList { get; set; }
    public unsafe OtherStoryTheaterDataList _otherStoryTheaterDataList { get; set; }
    public unsafe DantesNoteStoryTheaterDataList _dantesNoteStoryTheaterDataList { get; set; }
    public unsafe DantesNoteDetailInfoDataList _dantesNoteDetailInfoDataList { get; set; }
    public unsafe AnnouncerStaticDataList _announcerStaticDataList { get; set; }
    public unsafe AnnouncerStaticDataList _unequippableAnnouncerDataList { get; set; }
    public unsafe RestrictParticipationStaticDataList _restrictParticipationDataList { get; set; }
    public unsafe BattleResultHintStaticDataList _battleResultHint { get; set; }
    public unsafe RestrictParticipationInDungeonStaticDataList _restrictParticipationInDungeonDataList { get; set; }
    public unsafe IAPPriceTierStaticDataList _iapPriceTierStaticDataList { get; set; }
    public unsafe IAPProductStaticDataList _iapProductStaticDataList { get; set; }
    public unsafe IGProductStaticDataList _igProductStaticDataList { get; set; }
    public unsafe PaidShopUIDataList _paidShopUIDataList { get; set; }
    public unsafe ReturnPolicyTableDataList _returnPolicyTableDataList { get; set; }
    public unsafe GuideUIStaticDataList _guideUIStaticDataList { get; set; }
    public unsafe MirrorDungeonRentalFormationStaticDataList _mirrorDungeonRentalFormation { get; set; }
    public unsafe GreetingSentenceStaticDataList _greetingSentenceStaticDataList { get; set; }
    public unsafe GreetingWordStaticDataList _greetingWordStaticDataList { get; set; }
    public unsafe UserBannerConfigurationDataList _userBannerConfigurationDataList { get; set; }
    public unsafe UserBannerStaticDataList _userBannerStaticDataList { get; set; }
    public unsafe UserTicketConfigurationDataList _userticketConfigurationDataList { get; set; }
    public unsafe UserTicketLStaticDataList _userTicketLStaticDataList { get; set; }
    public unsafe UserTicketRStaticDataList _userTicketRStaticDataList { get; set; }
    public unsafe UserTicketEGOBGStaticDataList _userTicketEGOBGDataList { get; set; }
    public unsafe BattleCutSceneStaticDataList _battleCutSceneDataList { get; set; }
    public unsafe IllustPivotStaticDataList _unitInfoPersonalityPivotDataList { get; set; }
    public unsafe IllustPivotStaticDataList _unitInfoEgoPivotDataList { get; set; }
    public unsafe IllustPivotStaticDataList _vendingMachinePersonalityPivotDataList { get; set; }
    public unsafe IllustPivotStaticDataList _battleResultPersonalityPivotDataList { get; set; }
    public unsafe IllustPivotStaticDataList _storyTheaterPersonalityPivotDataList { get; set; }
    public unsafe IllustPivotStaticDataList _skinMainImagePivotDataList { get; set; }
    public unsafe GachaCGPanningStaticDataList _gachaCGPanningDataList { get; set; }
    public unsafe GachaCGPanningStaticDataList _gacksungCGPanningDataList { get; set; }
    public unsafe StageProgressRewardStaticDataList _stageProgressRewardDataList { get; set; }
    public unsafe CreditsDataList _creditsDataList { get; set; }
    public unsafe DateStaticDataList _dateDataList { get; set; }
    public unsafe ThreadDungeonStaticDataList _threadDungeonDataList { get; set; }
    public unsafe StageStaticDataList _threadDungeonBattleList { get; set; }
    public unsafe ExpDungeonStaticDataList _expDungeonDataList { get; set; }
    public unsafe StageStaticDataList _expDungeonBattleList { get; set; }
    public unsafe BossRaidStaticDataList _bossRaidDataList { get; set; }
    public unsafe RailwayDungeonStaticDataList _railwayDungeonDataList { get; set; }
    public unsafe RailwayDungeonBuffStaticDataList _RailwayDungeonBuffDataList_k__BackingField { get; set; }
    public unsafe StageStaticDataList _railwayDungeonBattleList { get; set; }
    public unsafe RewardDungeonStaticData _rewardDungeonStaticData { get; set; }
    public unsafe DungeonCommonStaticData _dungeonCommonData { get; set; }
    public unsafe AttendanceRewardsByPartDataList _attendanceRewardList { get; set; }
    public unsafe MainEventStaticDataList _mainEventStaticDataList { get; set; }
    public unsafe DailyLoginEventStaticData _dailyLoginEventStaticData { get; set; }
    public unsafe OpenStoryByDateStaticDataList _openStoryByDateStaticData { get; set; }
    public unsafe ControlCodeStaticData _controlCodeStaticData { get; set; }
    public unsafe ShortcutKeyStaticDataList _shortcutKeyStaticDataList { get; set; }
    public unsafe NewlyUpdatedContentStaticDataList _newlyUpdatedContentStaticDataList { get; set; }
    public unsafe UIExcutionPriorityStaticDataList _uiExcutionPriorityStaticDataList { get; set; }
    public unsafe StoryAutoModelChangeStaticDataList _storyAutoModelChangeStaticDataList { get; set; }
    public unsafe EventMissionStaticDataList _eventMissionStaticDataList { get; set; }
    public unsafe MissionStaticDataList _missionStaticDataList { get; set; }
    public unsafe MissionConditionStaticDataList _missionConditionStaticDataList { get; set; }
    public unsafe ScenarioAssetDataList _scenarioAssetDataList { get; set; }
    public unsafe StageQuestStaticDataList _stageQuestStaticDataList { get; set; }
    public unsafe SeasonFilterDataList _seasonFilterDataList { get; set; }
    public unsafe EtcFilterDataList _etcFilterDataList { get; set; }
    public unsafe LevelNumberAdjustmentDataList _levelNumberAdjustmentDataList { get; set; }
    public unsafe LoadingCgExceptionDataList _loadingCgExceptionDataList { get; set; }
    public unsafe MirrorDungeonBattleRewardStaticDataList _mirrorDungeonBattleRewardDataList { get; set; }
    public unsafe PersonalityVoiceStaticDataList _personalityVoiceStaticDataList { get; set; }
    public unsafe BattleQliphothUIDataList _battleQliphothUIDataList { get; set; }
    public unsafe BattleOrdealUIDataList _battleOrdealUIDataList { get; set; }
    public unsafe UseKillCountExtraStageDataList _useKillCountExtraStageDataList { get; set; }
    public unsafe LevelNumberAdjustmentValueDataList _levelNumberAdjustValueDataList { get; set; }
    public unsafe RentalPersonalityListStaticDataList _rentalPersonalityListStaticDataList { get; set; }
    public unsafe MirrorDungeonObservationEgoGiftStaticDataList _observationEgoGiftStaticDataList { get; set; }
    public unsafe MirrorDungeonConstraintStaticDataList _mirrorDungeonConstraintStaticDataList { get; set; }
    public unsafe ContinueStaticDataList _continueStaticDataList { get; set; }
    public unsafe ServerErrorCodeStaticDataList _serverErrorCodeStaticDataList { get; set; }
    public unsafe SkillMotionStaticDataList _skillMotionStaticDataList { get; set; }
    public unsafe SkinMasterDataList _skinMasterDataList { get; set; }
    public unsafe UnlockCodeAffectedPersonalitiesDataList _unlockCodeAffectedPersonalitiesDataList { get; set; }
    public unsafe FixedBgmStaticDataList _fixedBgmStaticDataList { get; set; }
    public unsafe EffectDataList _EffectDataList_k__BackingField { get; set; }
    public unsafe LobbyBGMStaticDataSet _LobbyBGM_k__BackingField { get; set; }
    public unsafe CharacterDataMediator _characterDataMediator { get; set; }
    public unsafe SkillDataMediator _skillDataMediator { get; set; }
    public unsafe EgoGiftDataMediator _egoGiftDataMediator { get; set; }
    public unsafe static string STATIC_DATA_INFO_LABEL { get; set; }
    public unsafe static string STATIC_DATA_INFO_ID { get; set; }
    public unsafe bool _isDataLoaded { get; set; }
    public unsafe ListedDict<BUFF_CATEGORY_KEYWORD, BuffStaticData> _categoryBuffList { get; set; }

    // Public Properties
    public unsafe CommonStaticData Common { get; }
    public unsafe SeasonInfoStaticDataList SeasonInfoList { get; }
    public unsafe CharacterStaticDataList CharacterList { get; }
    public unsafe ItemStaticDataList ItemList { get; }
    public unsafe SkillStaticDataList SkillList { get; }
    public unsafe PassiveStaticDataList PassiveList { get; }
    public unsafe BuffStaticDataList BuffList { get; }
    public unsafe DoubleStaticDataList DoubleBuffList { get; }
    public unsafe FactionBuffStaticDataList FactionBuffList { get; }
    public unsafe PersonalityPassiveStaticDataList PersonalityPassiveList { get; }
    public unsafe EgoStaticDataList EgoList { get; }
    public unsafe EgoStaticDataList EgoEmptyList { get; }
    public unsafe EGOGiftStaticDataList_MirrorDungeon MirrorDungeonEgoGiftList { get; }
    public unsafe PersonalityStaticDataList PersonalityStaticDataList { get; }
    public unsafe EnemyStaticDataList EnemyUnitList { get; }
    public unsafe AssistantStaticDataList AssistantUnitList { get; }
    public unsafe DanteAbilityStaticDataList DanteAbilityList { get; }
    public unsafe SkinStaticDataList SkinStaticDataList { get; }
    public unsafe AbnormalityPartStaticDataList AbnormalityPartList { get; }
    public unsafe AbnormalityStaticDataList AbnormalityUnitList { get; }
    public unsafe ChoiceEventStaticDataList ChoiceEventStaticDataList { get; }
    public unsafe ChoiceEventLocalizeCheckStaticDataList ChoiceEventLocalizeCheckList { get; }
    public unsafe PartStaticDataList partList { get; }
    public unsafe SubchapterDetailStaticDataList SubchapterDetailStaticDataList { get; }
    public unsafe StageStaticDataList abBattleStageList { get; }
    public unsafe StageStaticDataList dungeonBattleStageList { get; }
    public unsafe StageStaticDataList_MirrorDungeon mirrorDungeonBattleStageList { get; }
    public unsafe StageStaticDataList storyBattleStageList { get; }
    public unsafe StoryStaticDataList StoryList { get; }
    public unsafe StoryConfigStaticDataList StoryConfigList { get; }
    public unsafe DungeonStaticDataList DungeonList { get; }
    public unsafe StageNodeRewardStaticDataList StageNodeRewardList { get; }
    public unsafe MainStageMapSettingStaticDataList MainStageMapSettingList { get; }
    public unsafe GachaStaticDataList GachaList { get; }
    public unsafe RequireConditionDataList ConditionDataList { get; }
    public unsafe ChanceStaticDataList ChanceList { get; }
    public unsafe VendingMachineStaticDataList VendingMachineList { get; }
    public unsafe BattlePassStaticDataList BattlePassStaticDataList { get; }
    public unsafe MainStoryTheaterDataList MainStoryTheaterDataList { get; }
    public unsafe PersonalityStoryTheaterDataList PersonalityStoryTheaterDataList { get; }
    public unsafe MirrorWorldStoryTheaterDataList MirrorWorldStoryDataList { get; }
    public unsafe OtherStoryTheaterDataList OtherStoryTheaterDataList { get; }
    public unsafe DantesNoteStoryTheaterDataList DantesNoteStoryTheaterDataList { get; }
    public unsafe DantesNoteDetailInfoDataList DantesNoteDetailInfoDataList { get; }
    public unsafe RestrictParticipationStaticDataList RestrictParticipationDataList { get; }
    public unsafe BattleResultHintStaticDataList BattleResultHint { get; }
    public unsafe RestrictParticipationInDungeonStaticDataList RestrictParticipationInDungeonDataList { get; }
    public unsafe LocalizedBannerDataList LocalizedBannerList { get; }
    public unsafe UIColorStaticDataList UIColorList { get; }
    public unsafe DungeonMapStaticDataList DungeonMapList { get; }
    public unsafe StoryDungeonMapIllustStaticDataList StoryDungeonMapIllustStaticData { get; }
    public unsafe StoryDungeonMapTextStaticDataList StoryDungeonMapTextStaticDataList { get; }
    public unsafe DungeonEventStaticDataList DungeonEventList { get; }
    public unsafe TeamPositionDataList TeamPositionList { get; }
    public unsafe AnnouncerStaticDataList AnnouncerStaticDataList { get; }
    public unsafe AnnouncerStaticDataList UnequippableAnnouncerDataList { get; }
    public unsafe IAPPriceTierStaticDataList IAPPriceTierStaticDataList { get; }
    public unsafe IAPProductStaticDataList IAPProductStaticDataList { get; }
    public unsafe IGProductStaticDataList IGProductStaticDataList { get; }
    public unsafe PaidShopUIDataList PaidShopUIDataList { get; }
    public unsafe ReturnPolicyTableDataList ReturnPolicyTableDataList { get; }
    public unsafe GuideUIStaticDataList GuideUIStaticDataList { get; }
    public unsafe GreetingSentenceStaticDataList GreetingSentenceStaticDataList { get; }
    public unsafe GreetingWordStaticDataList GreetingWordStaticDataList { get; }
    public unsafe UserBannerConfigurationDataList UserBannerConfigurationDataList { get; }
    public unsafe UserBannerStaticDataList UserBannerStaticDataList { get; }
    public unsafe UserTicketConfigurationDataList UserTicketConfigurationDataList { get; }
    public unsafe UserTicketLStaticDataList UserTicketLStaticDataList { get; }
    public unsafe UserTicketRStaticDataList UserTicketRStaticDataList { get; }
    public unsafe UserTicketEGOBGStaticDataList UserTicketEGOBGStaticDataList { get; }
    public unsafe BattleCutSceneStaticDataList BattleCutSceneDataList { get; }
    public unsafe IllustPivotStaticDataList UnitInfoPersonalityPivotDataList { get; }
    public unsafe IllustPivotStaticDataList UnitInfoEgoPivotDataList { get; }
    public unsafe IllustPivotStaticDataList VendingMachinePersonalityPivotDataList { get; }
    public unsafe IllustPivotStaticDataList BattleResultPersonalityPivotDataList { get; }
    public unsafe IllustPivotStaticDataList StoryTheaterPersonalityPivotDataList { get; }
    public unsafe IllustPivotStaticDataList SkinMainImagePivotDataList { get; }
    public unsafe AbnormalityPartStatusUIStaticDataList AbnormalityPartStatusDataList { get; }
    public unsafe GachaCGPanningStaticDataList GachaCGPanningDataList { get; }
    public unsafe GacksungCGPanningStaticDataList GacksungCGPanningDataList { get; }
    public unsafe StageProgressRewardStaticDataList StageProgressRewardDataList { get; }
    public unsafe CreditsDataList CreditsDataList { get; }
    public unsafe GrowthRewardStaticDataList GrowthRewardList { get; }
    public unsafe DateStaticDataList DateDataList { get; }
    public unsafe AttendanceRewardsByPartDataList AttendanceRewardList { get; }
    public unsafe MainEventStaticDataList MainEventStaticDataList { get; }
    public unsafe DailyLoginEventStaticData DailyLoginEventStaticData { get; }
    public unsafe OpenStoryByDateStaticDataList OpenStoryByDateStaticData { get; }
    public unsafe ControlCodeStaticData ControlCodeStaticData { get; }
    public unsafe ShortcutKeyStaticDataList ShortcutKeyStaticDataList { get; }
    public unsafe NewlyUpdatedContentStaticDataList NewlyUpdatedContentStaticDataList { get; }
    public unsafe UIExcutionPriorityStaticDataList UIExcutionPriorityStaticDataList { get; }
    public unsafe EventMissionStaticDataList EventMissionStaticDataList { get; }
    public unsafe MissionStaticDataList MissionStaticDataList { get; }
    public unsafe MissionConditionStaticDataList MissionConditionStaticDataList { get; }
    public unsafe ScenarioAssetDataList ScenarioAssetDataList { get; }
    public unsafe StageQuestStaticDataList StageQuestStaticDataList { get; }
    public unsafe SeasonFilterDataList SeasonFilterDataList { get; }
    public unsafe EtcFilterDataList EtcFilterDataList { get; }
    public unsafe LevelNumberAdjustmentDataList LevelNumberAdjustDataList { get; }
    public unsafe LoadingCgExceptionDataList LoadingCgExceptionDataList { get; }
    public unsafe MirrorDungeonBattleRewardStaticDataList MirrorDungeonBattleRewardDataList { get; }
    public unsafe StoryAutoModelChangeStaticDataList StoryAutoModelChangeStaticDataList { get; }
    public unsafe PersonalityVoiceStaticDataList PersonalityVoiceStaticDataList { get; }
    public unsafe BuffByFormationStaticDataList BuffByFormationStaticDataList { get; set; }
    public unsafe BattleQliphothUIDataList BattleQliphothUIDataList { get; }
    public unsafe BattleOrdealUIDataList BattleOrdealUIDataList { get; }
    public unsafe UseKillCountExtraStageDataList UseKillCountExtraStageDataList { get; }
    public unsafe LevelNumberAdjustmentValueDataList LevelNumberAdjustValueDataList { get; }
    public unsafe RentalPersonalityListStaticDataList RentalPersonalityListStaticDataList { get; }
    public unsafe MirrorDungeonObservationEgoGiftStaticDataList ObservationEgoGiftStaticDataList { get; }
    public unsafe MirrorDungeonConstraintStaticDataList MirrorDungeonConstraintStaticDataList { get; }
    public unsafe ContinueStaticDataList ContinueStaticDataList { get; }
    public unsafe ServerErrorCodeStaticDataList ServerErrorCodeStaticDataList { get; }
    public unsafe SkinMasterDataList SkinMasterDataList { get; }
    public unsafe UnlockCodeAffectedPersonalitiesDataList UnlockCodeAffectedPersonalitiesDataList { get; }
    public unsafe FixedBgmStaticDataList FixedBgmStaticDataList { get; }
    public unsafe StageStaticDataList BossRaidBattleStageList { get; }
    public unsafe MirrorDungeonStaticDataList MirrorDungeonInfoList { get; }
    public unsafe MirrorDungeonEncounterInfoStaticDataList MirrorDungeonEncounterInfoList { get; }
    public unsafe MirrorDungeonGlobalEncounterInfoStaticDataList MirrorDungeonGlobalEncounterInfoList { get; }
    public unsafe MirrorDungeonGenerateNodePoolStaticDataList mirrorDungeonGenerateNodePoolStaticDataList { get; }
    public unsafe MirrorDungeonEgoGiftDropPoolStaticDataList MirrordungeonEgoGiftDropPoolStaticDataList { get; }
    public unsafe MirrorDungeonEventAcquirableEgoGiftsStaticDataList MirrorDungeonEventAcquirableEgoGiftStaticDataList { get; }
    public unsafe MirrorDungeonStartBuffStaticDataList MirrorDungeonStartBuffStaticDataList { get; }
    public unsafe MirrorDungeonCostPerBattleStaticDataList MirrorDungeonCostPerBattleDataList { get; }
    public unsafe MirrorDungeonCommonStaticData MirrorDungeonCommon { get; }
    public unsafe HellsChickenEventStaticData HellsChickenEventStaticData { get; }
    public unsafe EventStaticDataList EventList { get; }
    public unsafe ThreadDungeonStaticDataList ThreadDungeonDataList { get; }
    public unsafe StageStaticDataList ThreadDungeonBattleList { get; }
    public unsafe ExpDungeonStaticDataList ExpDungeonDataList { get; }
    public unsafe StageStaticDataList ExpDungeonBattleList { get; }
    public unsafe BossRaidStaticDataList BossRaidDataList { get; }
    public unsafe RailwayDungeonStaticDataList RailwayDungeonDataList { get; }
    public unsafe RailwayDungeonBuffStaticDataList RailwayDungeonBuffDataList { get; set; }
    public unsafe StageStaticDataList RailwayDungeonBattleList { get; }
    public unsafe RewardDungeonStaticData RewardDungeonStaticData { get; }
    public unsafe DungeonCommonStaticData DungeonCommonData { get; }
    public unsafe EffectDataList EffectDataList { get; }
    public unsafe LobbyBGMStaticDataSet LobbyBGM { get; }
    public unsafe CharacterDataMediator CharacterDataMediator { get; }
    public unsafe SkillDataMediator SkillDataMediator { get; }
    public unsafe EgoGiftDataMediator EgoGiftDataMediator { get; }
    public unsafe bool IsDataLoaded { get; }

    // Methods
    public unsafe ProjectGSStaticData GetProjectGSStaticData() { return default; }
    public unsafe ProjectGSCombosStaticDataList GetProjectGSCombosDataList() { return default; }
    public unsafe ProjectGSLessonsStaticDataList GetProjectGSLessonsDataList() { return default; }
    public unsafe ProjectGSSchedulesStaticDataList GetProjectGSSchedulesDataList() { return default; }
    public unsafe MirrorDungeonRentalFormationStaticDataList GetMirrorDungeonRentalFormation() { return default; }
    public unsafe MirrorDungeonThemeFloorStaticDataList GetMirrorDungeonThemeFloorStaticDataList() { return default; }
    public unsafe void LoadStaticData() { }
    public unsafe void ReturnLoaded() { }
    public unsafe void LoadAllStaticDataForTest(HashSet<string> onlyIncludeIds = null) { }
    public unsafe void LoadIStaticDataLoader(IStaticDataLoader staticDataLoader) { }
    public unsafe void LoadStaticDataFromJsonFile(string dataClass, List<JSONNode> nodeList) { }
    public unsafe BuffStaticData GetBuffData(string name) { return default; }
    public unsafe List<BuffStaticData> GetDataListByCategoryKeyword(BUFF_CATEGORY_KEYWORD category) { return default; }
    public unsafe StageStaticData GetDungeonStage(int id, bool isAbBattle, DUNGEON_TYPES dungeon_type) { return default; }
    public unsafe StageStaticData GetDungeonStage(int id, bool isAbBattle, ENTER_STAGE_TYPE dungeon_type) { return default; }
    public unsafe StageStaticData GetStage(int id) { return default; }
    public unsafe int GetConsumedStaminaAsEnkephalin(int stageId, STAGEMAP_STAGENODE_TYPE nodeType) { return default; }
    public unsafe EGOGiftStaticData GetEgoGift(int id) { return default; }
    public unsafe EGOGiftStaticData_MirrorDungeon GetMirrorEgoGift(int id) { return default; }
    public unsafe MirrorDungeonBattleCostCalculator GetMirrorDungeonCostCalculator(int floorIndex, int themeId, bool isHardMode) { return default; }
    public unsafe virtual void RandomizeCryptoKey(int index) { }
    public unsafe void ReleaseSingletonForUnityEditor() { }
    public unsafe StaticDataManager() { }
    public StaticDataManager(IntPtr pointer) : base(pointer) { }
    static StaticDataManager() { }
}


using System;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

public class BattleEgoModel : EgoInfoModel
{
    // Enums
    public enum EQUIP_TYPE
    {
        NOT_EQUIP,
        VOLUNTARILY_USED_RESOURCE,
        VOLUNTARILY_DANTE,
        FORCE_TO_EQUIP
    }

    // Nested Classes
    public class EgoResourceRecord : Il2CppSystem.Object
    {
        // Properties
        public int _defaultCost { get; set; }
        public int _usedCost { get; set; }

        // Constructors
        public EgoResourceRecord(int cost) : base(default(System.IntPtr)) { }
        public EgoResourceRecord(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public virtual void ReCalculateDefaultCost(int adder) { }
        public virtual int GetCost(bool isOverClock, UnitSinModel originSin, ATTRIBUTE_TYPE type) { return default; }
        public int GetReturnCostOnErode() { return default; }
        public void ResetUsedCostAsDefault() { }
        public int GetUsedCost() { return default; }
        public void ClearUsedCost() { }
        public void SetUsedCost(int usedAmount) { }
    }

    public class DefaultRecord : EgoResourceRecord
    {
        // Properties
        public int _overClockCost { get; set; }
        public static float _OVER_CLOCK_CORRECTION { get; set; }
        public CustomEgoSkillExchangerBase _customEgoSkillExchanger { get; set; }

        // Constructors
        public DefaultRecord(int cost) : base(default(System.IntPtr)) { }
        public DefaultRecord(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public void AddCustomScript(CustomEgoSkillExchangerBase script) { }
        public override void ReCalculateDefaultCost(int adder) { }
        public override int GetCost(bool isOverClock, UnitSinModel sinModel, ATTRIBUTE_TYPE type) { return default; }
        public bool IsOverClock() { return default; }
        public int GetDefaultCost() { return default; }
        public int GetOverclockCost() { return default; }
        public void OverwriteDefaultCost(int overwriteDefaultCost) { }
        public void OverwriteOverclockCost(int overwriteOverclockCost) { }
    }

    public class UpgradeRecord : EgoResourceRecord
    {
        // Properties
        public int _upgradeCost { get; set; }

        // Constructors
        public UpgradeRecord(int cost) : base(default(System.IntPtr)) { }
        public UpgradeRecord(System.IntPtr pointer) : base(pointer) { }

        // Methods
        public override int GetCost(bool isOverClock, UnitSinModel sinModel, ATTRIBUTE_TYPE type) { return default; }
        public bool IsUpgrade() { return default; }
    }

    // Properties
    public Dictionary<ATTRIBUTE_TYPE, DefaultRecord> _egoRequirement { get; set; }
    public Dictionary<ATTRIBUTE_TYPE, UpgradeRecord> _upgradeRequirement { get; set; }
    public SKILL_TYPE _settledEgoType { get; set; }
    public EQUIP_TYPE _equipType { get; set; }
    public UNIT_FACTION _faction { get; set; }
    public UnitSinModel _originSin { get; set; }
    public bool _erodedOnStartBehaviour { get; set; }
    public CustomEgoSkillExchangerBase _customEgoSkillExchanger { get; set; }
    public SkillModel _awakeningSkillModel { get; set; }
    public SkillModel _corrosionSkillModel { get; set; }
    public EQUIP_TYPE EequipType { get; }
    public UnitSinModel OriginSin { get; }
    public SinManager _sinManager { get; }
    public SkillModel AwakeningSkillModel { get; }
    public SkillModel CorrosionSkillModel { get; }

    // Constructors
    public BattleEgoModel(UNIT_FACTION faction, EgoStaticData egoData, int interpretationLevel) : base(default(System.IntPtr)) { }
    public BattleEgoModel(System.IntPtr pointer) : base(pointer) { }

    // Methods
    public void ClearCache() { }
    public void RecalculateEgoResource(BattleUnitModel unit) { }
    public bool HasCorrosionEgo(int egoSkillID, out int corrionEgoSkillID)
    {
        corrionEgoSkillID = default;
        return default;
    }
    public ATTRIBUTE_TYPE GetAttributeType(bool iscorrosion = false) { return default; }
    public void EquipEgo(UnitSinModel sin, EQUIP_TYPE equipType) { }
    public void ChangeToOverClock(EQUIP_TYPE equipType) { }
    public void UpgradeEgo(EQUIP_TYPE equipType) { }
    public void UnEquipEgo(bool isReturn) { }
    public void UseCost(bool isOverClock) { }
    public int GetMpUseCostAdderByEGO(int calculatedMpCost, BattleActionModel action, bool isOverClock) { return default; }
    public void UseUpgradeCost(EQUIP_TYPE equipType) { }
    public void SettleEgoType(bool isStick, SKILL_TYPE egoType) { }
    public bool GetOverClockState(out SKILL_TYPE egoType)
    {
        egoType = default;
        return default;
    }
    public void SetErode() { }
    public bool IsErodedOnStartBehaviour() { return default; }
    public void OnRoundEnd_After() { }
    public bool GetExpectedOverClockStateIfOverClock(SinActionModel currentSinAction, out SKILL_TYPE changedEgoType)
    {
        changedEgoType = default;
        return default;
    }
    public bool IsExpectedUpgradeSkill(SinActionModel currentSinAction, out SKILL_TYPE changedEgoType)
    {
        changedEgoType = default;
        return default;
    }
    public bool GetEgoSkillTypeState(SKILL_TYPE defaultEgoType, bool isStickState, out SKILL_TYPE changedEgoType)
    {
        changedEgoType = default;
        return default;
    }
    public bool IsOverClock() { return default; }
    public bool IsUpgrade() { return default; }
    public bool IsUpgradableSkill() { return default; }
    public void ReturnCost() { }
    public void ReturnCostOnErode() { }
    public void ReturnUpgradeCost() { }
    public void UseCorrisionEgoSkillCostDuringBattle(int corrisionSkillID) { }
    public void ResetUsedCost() { }
    public void MakeStuckInSinActionModel() { }
    public bool IsAvailableEgo() { return default; }
    public Il2CppStructArray<AttributeNeed> GetUpgradeResourceNeedArray() { return default; }
    public Il2CppStructArray<AttributeNeed> GetResourceNeedArray() { return default; }
    public int GetNeedResourceCount(ATTRIBUTE_TYPE attributeType, bool isOverClock) { return default; }
    public int GetCurrentUsedCost(ATTRIBUTE_TYPE attributeType) { return default; }
    public int GetCurrentRealUsedCost(ATTRIBUTE_TYPE attributeType) { return default; }
    public bool IsEgoEquiped() { return default; }
    public BATTLE_EGO_STATE GetEgoState(SinActionModel sinAction, out EGO_DISABLE_TYPE disableType)
    {
        disableType = default;
        return default;
    }
    public SkillModel GetNewSkillModel(bool isAwakeningSkill) { return default; }
    public int GetAwakeningSkillID() { return default; }
    public int GetCorrosionSkillID() { return default; }
    public List<SkillStaticData> GetEgoAwakeningSkillStaticDataList() { return default; }
    public List<SkillStaticData> GetEgoCorrosionSkillStaticDataList() { return default; }
    public bool IsMatchedEgo(int skillID) { return default; }
}