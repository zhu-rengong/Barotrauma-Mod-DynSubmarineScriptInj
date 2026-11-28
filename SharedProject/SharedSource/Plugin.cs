namespace Barotrauma.DynSubmarineScriptInj;

public sealed partial class Plugin : IBarotraumaPlugin
{
    private static WeakReference<IEventService>? eventService;

    internal static IEventService EventService
    {
        get
        {
            IEventService service = LuaCsSetup.Instance.EventService;
            eventService = new(service);
            return service;
        }
    }

    public void Init()
    {
        PluginServiceProvider.GetService<IHarmonyProvider>().PatchAll();
    }

    public void OnContentLoaded()
    {
    }

    public void Dispose()
    {
        if (eventService is not null
            && eventService.TryGetTarget(out IEventService? service)
            && service is { IsDisposed: false })
        {
            service.ClearAllEventSubscribers<IEventDynSubmarineScriptInjRoundStarting>();
        }

        eventService = null;
    }
}
