using RemoteAdmin;
using Vanish.Commands;

namespace Vanish.Managers;

/// <summary>
/// Manages registration of the plugin's client console commands.
/// </summary>
internal static class CommandManager
{
    /// <summary>
    /// The command that toggles vanish for the issuing player.
    /// </summary>
    private static readonly VanishCommand VanishCommand = new();

    /// <summary>
    /// The command that toggles super vanish for the issuing player.
    /// </summary>
    private static readonly SuperVanishCommand SuperVanishCommand = new();

    /// <summary>
    /// The command that toggles vanish state temporarily for the issuing player.
    /// </summary>
    private static readonly VanishRevealCommand VanishRevealCommand = new();

    /// <summary>
    /// Registers the vanish commands with the game's client console command handler.
    /// Must run after <see cref="VanishPlugin.Instance"/> and the config are available,
    /// since the commands read their names and aliases from the config.
    /// </summary>
    internal static void Initialize()
    {
        QueryProcessor.DotCommandHandler.RegisterCommand(VanishCommand);
        QueryProcessor.DotCommandHandler.RegisterCommand(SuperVanishCommand);
        QueryProcessor.DotCommandHandler.RegisterCommand(VanishRevealCommand);
    }

    /// <summary>
    /// Unregisters the vanish commands from the game's client console command handler.
    /// </summary>
    internal static void Uninitialize()
    {
        QueryProcessor.DotCommandHandler.UnregisterCommand(VanishCommand);
        QueryProcessor.DotCommandHandler.UnregisterCommand(SuperVanishCommand);
        QueryProcessor.DotCommandHandler.UnregisterCommand(VanishRevealCommand);
    }
}