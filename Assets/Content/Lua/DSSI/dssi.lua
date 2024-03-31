local log = require "utilbelt.logger" ("DSSI")
local think = require "utilbelt.think"
local wait = require "utilbelt.wait"

local Type_SubmarineFile = LuaUserData.GetType("Barotrauma.SubmarineFile")

---@type { [string]:{ [string]:function } }
local existingHooks = {}

---@param name string
---@param identifier string
---@param func function
function DSSI.Hook(name, identifier, func)
    Hook.Add(name, identifier, func)
    if existingHooks[name] == nil then existingHooks[name] = {} end
    existingHooks[name][identifier] = func
    log(("Added a Hook(name:%s, identifier:%s)"):format(name, identifier))
end

---@param args thinkargs
function DSSI.Think(args)
    if think(args) then
        local name = "think"
        if existingHooks[name] == nil then existingHooks[name] = {} end
        existingHooks[name][args.identifier] = args[1]
        log(("Added a special Hook(name:think, identifier:%s)"):format(args.identifier))
    end
end

---@param name string
---@param identifier string
function DSSI.Unhook(name, identifier)
    if existingHooks[name] and existingHooks[name][identifier] then
        Hook.Remove(name, identifier)
        existingHooks[name][identifier] = nil
        log(("Removed a Hook(name:%s, identifier:%s)"):format(name, identifier))
    else
        log(("Tried to remove a nonexisting Hook(name:%s, identifier:%s)"):format(name, identifier), 'w')
    end
end

---@param submarineInfo? Barotrauma.SubmarineInfo
local function inject(submarineInfo)
    if submarineInfo == nil then
        submarineInfo = Submarine.MainSub.Info
    end

    ---@type Barotrauma.ContentPackage
    local submarineContentPackage
    for contentPackage in ContentPackageManager.EnabledPackages.All do
        for submarineFile in contentPackage.GetFiles(Type_SubmarineFile) do
            if submarineFile.Path.Value == submarineInfo.FilePath then
                submarineContentPackage = contentPackage
                break
            end
        end
        if submarineContentPackage then break end
    end
    if submarineContentPackage == nil then
        log(("ContentPackage of the SubmarineInfo(path: '%s') was not found!"):format(submarineInfo.FilePath), 'w')
        return
    end
    local pathWithoutFileExtension = submarineInfo.FilePath:sub(1, -5)
    local file = pathWithoutFileExtension .. ".lua"
    if File.Exists(file) then
        log(("Injecting script(%s)"):format(file))
        loadfile(file)(submarineContentPackage.Path
            :gsub("\\", "/")
            :gsub(("/filelist.xml"):gsub("%a", function(c)
                return ("[%s%s]"):format(c:lower(), c:upper())
            end), ""), submarineInfo)
    else
        log(("Failed to inject script(%s) since it was not found!"):format(file), 'w')
    end
    Hook.Call("dssi.inject.after", submarineInfo)
end

if SERVER then
    Hook.Patch("DSSI", "Barotrauma.Networking.GameServer", "StartGame", {
        "Barotrauma.SubmarineInfo",
        "Barotrauma.SubmarineInfo",
        "Barotrauma.GameModePreset",
        "Barotrauma.CampaignSettings"
    }, function(_, ptable)
        inject(ptable["selectedSub"])
    end, Hook.HookMethodType.Before)
else
    Hook.Patch("DSSI", "Barotrauma.GameSession", "StartRound", {
            "Barotrauma.LevelData",
            "System.Boolean",
            "Barotrauma.SubmarineInfo",
            "Barotrauma.SubmarineInfo"
        },
        ---@param gameSession Barotrauma.GameSession
        function(gameSession)
            if gameSession.SubmarineInfo then
                inject(gameSession.SubmarineInfo)
            end
        end, Hook.HookMethodType.Before
    )
end

Hook.Add("roundEnd", "DSSI", function()
    log("Unhooking...")
    for name, hookFunctions in pairs(existingHooks) do
        for identifier, _ in pairs(hookFunctions) do
            DSSI.Unhook(name, identifier)
        end
    end
end)

wait { inject, ingame = true }
