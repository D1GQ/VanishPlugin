using HarmonyLib;
using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using Vanish.Data;
using Vanish.Managers;
using Vanish.Modules;
using static Vanish.VanishPlugin;

namespace Vanish;

internal partial class VanishPlugin : Plugin<VanishConfig>
{
    public override string Name => PluginInfo.PluginName;

    public override string Description => PluginInfo.PluginDescription;

    public override string Author => PluginInfo.PluginAuthor;

    public override Version Version => new(PluginInfo.PluginVersion);

    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);

    internal static VanishPlugin Instance { get; private set; } = null!;
    internal static Harmony Harmony { get; private set; } = null!;
    private static readonly EventsHandler EventsHandler = new();

    public override void Enable()
    {
        Instance = this;
        DataManager.Initialize();
        Harmony = new(PluginInfo.PluginGuid);
        Harmony.PatchAll();
        CommandManager.Initialize();
        CustomHandlersManager.RegisterEventsHandler(EventsHandler);
    }

    public override void Disable()
    {
        if (Harmony != null)
        {
            Harmony.UnpatchAll();
            Harmony = null!;
        }
        CommandManager.Uninitialize();
        CustomHandlersManager.UnregisterEventsHandler(EventsHandler);

        Instance = null!;
    }
}
