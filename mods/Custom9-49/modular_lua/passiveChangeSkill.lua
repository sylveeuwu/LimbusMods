local SPECIAL_PHASE_KEY = 6900198
local DEATH_MARK_KEY = 6900199
local SPECIAL_SKILL_ID = 6900101

local REPLACEABLE_SKILLS = {
    133701,
    133702,
    133703,
    133704,
    133705,
    133706,
    133707,
    6900101,
}

function forceSpecialSkill()
    local phase = getdata("Self", SPECIAL_PHASE_KEY) or 0
    local deathMark = getdata("Self", DEATH_MARK_KEY) or 0
    if phase ~= 2 or deathMark ~= 0 then return end

    for _, skillId in ipairs(REPLACEABLE_SKILLS) do
        skillslotreplace(0, skillId, SPECIAL_SKILL_ID)
    end
end

function tryReplaceSkills()
    forceSpecialSkill()
end
