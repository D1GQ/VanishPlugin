using CommandSystem;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using Vanish.Data;
using Vanish.Enums;
using Vanish.Managers;
using Vanish.Utilities;

namespace Vanish.Commands;

/// <summary>
/// Client command that toggles vanish for the issuing player, making them invisible.
/// </summary>
internal sealed class VanishCommand : ICommand
{
    public string Command => VanishPlugin.Instance.Config.VanishCommandAliases.Length > 0 ?
        VanishPlugin.Instance.Config.VanishCommandAliases[0] : "vanish";

    public string[] Aliases => VanishPlugin.Instance.Config.VanishCommandAliases.Length > 1 ?
        [.. VanishPlugin.Instance.Config.VanishCommandAliases.Skip(1)] : [];

    public string Description => "Toggles vanish, making you invisible to other players.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (!string.IsNullOrEmpty(VanishPlugin.Instance.Config.VanishPermissionIdentifier))
        {
            if (!sender.HasPermission(VanishPlugin.Instance.Config.VanishPermissionIdentifier))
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
                response = "You cannot go into Vanish as a SCP!";
                return false;
            }

            bool inVanish = player.UserId.GetUserVanishMode() == VanishMode.Vanish;
            if (!inVanish)
            {
                DataManager.VanishData.SetUserVanishMode(player.UserId, VanishMode.Vanish);
                response = "You are now invisible!";
            }
            else
            {
                DataManager.VanishData.SetUserVanishMode(player.UserId, VanishMode.None);
                VanishManager.SetVanishReveal(player.UserId, false);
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