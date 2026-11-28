namespace Barotrauma.DynSubmarineScriptInj;

public sealed partial class Plugin : IBarotraumaPlugin
{
    private static IEventService? eventService;

    internal static IEventService EventService => eventService ??= LuaCsSetup.Instance.EventService;

    public void Init()
    {
        PluginServiceProvider.GetService<IHarmonyProvider>().PatchAll();
    }

    public void OnContentLoaded()
    {
    }

    public void Dispose()
    {
        if (eventService is { IsDisposed: false })
        {
            eventService.ClearAllEventSubscribers<IEventDynSubmarineScriptInjRoundStarting>();
        }

        eventService = null;
    }
}
