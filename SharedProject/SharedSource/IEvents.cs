using Barotrauma.LuaCs.Events;

namespace Barotrauma.DynSubmarineScriptInj;

public interface IEventDynSubmarineScriptInjRoundStarting : IEvent<IEventDynSubmarineScriptInjRoundStarting>
{
#if CLIENT
    void OnRoundStartingForDSSI(GameSession gameSession);

    static IEventDynSubmarineScriptInjRoundStarting IEvent<IEventDynSubmarineScriptInjRoundStarting>.GetLuaRunner(IDictionary<string, LuaCsFunc> luaFunc)
        => new LuaWrapper(luaFunc);

    public sealed class LuaWrapper : LuaWrapperBase, IEventDynSubmarineScriptInjRoundStarting
    {
        public LuaWrapper(IDictionary<string, LuaCsFunc> luaFuncs) : base(luaFuncs)
        {

        }

        public void OnRoundStartingForDSSI(GameSession gameSession)
        {
            LuaFuncs[nameof(OnRoundStartingForDSSI)](gameSession.SubmarineInfo);
        }
    }
#endif

#if SERVER
    void OnRoundStartingForDSSI(SubmarineInfo selectedSub);

    static IEventDynSubmarineScriptInjRoundStarting IEvent<IEventDynSubmarineScriptInjRoundStarting>.GetLuaRunner(IDictionary<string, LuaCsFunc> luaFunc)
        => new LuaWrapper(luaFunc);

    public sealed class LuaWrapper : LuaWrapperBase, IEventDynSubmarineScriptInjRoundStarting
    {
        public LuaWrapper(IDictionary<string, LuaCsFunc> luaFuncs) : base(luaFuncs)
        {

        }

        public void OnRoundStartingForDSSI(SubmarineInfo selectedSub)
        {
            LuaFuncs[nameof(OnRoundStartingForDSSI)](selectedSub);
        }
    }
#endif
}
