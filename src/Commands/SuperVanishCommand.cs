using CommandSystem;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using Vanish.Data;
using Vanish.Enums;
using Vanish.Managers;
using Vanish.Utilities;

namespace Vanish.Commands;

/// <summary>
/// Client command that toggles super vanish for the issuing player, making them invisible
/// and hiding them from the online player list.
/// </summary>
[CommandHandler(typeof(ClientCommandHandler))]
internal sealed class SuperVanishCommand : ICommand
{
    public string Command => "supervanish";

    public string[] Aliases => ["sv"];

    public string Description => "Toggles super vanish, making you invisible and hiding you from the online player list.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (!string.IsNullOrEmpty(VanishPlugin.Instance.Config.VanishPermissionIdentifier))
        {
            if (!sender.HasPermission(VanishPlugin.Instance.Config.SuperVanishPermissionIdentifier))
            {
                response = "You don't have permission to use this command.";
                return false;
            }
        }

        var player = Player.Get(sender);
        if (player != null)
        {
            if (player.Team == PlayerRoles.Team.SCPs)
            {
                response = "You cannot go into Super Vanish as a SCP!";
                return false;
            }

            bool inSuperVanish = player.UserId.GetUserVanishMode() == VanishMode.SuperVanish;
            if (!inSuperVanish)
            {
                DataManager.VanishData.SetUserVanishMode(player.UserId, VanishMode.SuperVanish);
                response = "You are now invisible and no longer appear online!";
            }
            else
            {
                DataManager.VanishData.SetUserVanishMode(player.UserId, VanishMode.None);
                response = "You are now visible!";
            }

            DataManager.SaveVanishData();
            VanishManager.UpdateAllVanished();

            return true;
        }

        response = "Unknown error occurred!";
        return false;
    }
}