using HarmonyLib;

namespace DynSubmarineScriptInj;

public partial class Plugin : IAssemblyPlugin
{
    [HarmonyPatch(declaringType: typeof(GameSession))]
    [HarmonyPatch(methodName: nameof(GameSession.StartRound))]
    [HarmonyPatch(argumentTypes: [
            typeof(LevelData),
            typeof(bool),
            typeof(SubmarineInfo),
            typeof(SubmarineInfo),
        ])]
    class GameSession_StartRound
    {
        [HarmonyPrefix]
        static void PreInit(GameSession __instance)
        {
            EventService.PublishEvent<IEventDynSubmarineScriptInjRoundStarting>(x => x.OnRoundStartingForDSSI(__instance));
        }
    }
}
