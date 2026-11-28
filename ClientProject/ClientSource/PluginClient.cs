using HarmonyLib;

namespace Barotrauma.DynSubmarineScriptInj;

public sealed partial class Plugin
{
    [HarmonyPatch(typeof(GameSession), nameof(GameSession.StartRound), [typeof(LevelData), typeof(bool)])]
    private static class GameSessionStartRoundPatch
    {
        [HarmonyPrefix]
        private static void Prefix(GameSession __instance)
        {
            EventService.PublishEvent<IEventDynSubmarineScriptInjRoundStarting>(x => x.OnRoundStartingForDSSI(__instance));
        }
    }
}
