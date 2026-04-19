using Barotrauma.Networking;
using HarmonyLib;

namespace DynSubmarineScriptInj
{
    public partial class Plugin : IAssemblyPlugin
    {
        [HarmonyPatch(declaringType: typeof(GameServer))]
        [HarmonyPatch(methodName: nameof(GameServer.StartGame))]
        class GameServer_StartGame
        {
            [HarmonyPrefix]
            static void PreInit(SubmarineInfo selectedSub)
            {
                EventService.PublishEvent<IEventDynSubmarineScriptInjRoundStarting>(x => x.OnRoundStartingForDSSI(selectedSub));
            }
        }
    }
}
