using Barotrauma.Networking;
using HarmonyLib;

namespace Barotrauma.DynSubmarineScriptInj;

public sealed partial class Plugin
{
    [HarmonyPatch(typeof(GameServer), nameof(GameServer.StartGame), [
        typeof(SubmarineInfo),
        typeof(SubmarineInfo),
        typeof(Option<SubmarineInfo>),
        typeof(GameModePreset),
        typeof(CampaignSettings),
    ])]
    private static class GameServerStartGamePatch
    {
        [HarmonyPrefix]
        private static void Prefix(SubmarineInfo selectedSub)
        {
            EventService.PublishEvent<IEventDynSubmarineScriptInjRoundStarting>(x => x.OnRoundStartingForDSSI(selectedSub));
        }
    }
}
