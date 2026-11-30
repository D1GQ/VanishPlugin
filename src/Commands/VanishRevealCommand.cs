using CommandSystem;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using Vanish.Enums;
using Vanish.Managers;
using Vanish.Utilities;

namespace Vanish.Commands;

/// <summary>
/// Client command that temporarily toggles vanish for the issuing player, making them temporarily visible.
/// </summary>
internal sealed class VanishRevealCommand : ICommand
{
    public string Command => VanishPlugin.Instance.Config.VanishRevealCommandAliases.Length > 0 ?
        VanishPlugin.Instance.Config.VanishRevealCommandAliases[0] : "vanishreveal";

    public string[] Aliases => VanishPlugin.Instance.Config.VanishRevealCommandAliases.Length > 1 ?
        [.. VanishPlugin.Instance.Config.VanishRevealCommandAliases.Skip(1)] : [];

    public string Description => "Allows you to temporarily reveal yourself in vanish without losing side effects.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (!string.IsNullOrEmpty(VanishPlugin.Instance.Config.VanishPermissionIdentifier) ||
            !string.IsNullOrEmpty(VanishPlugin.Instance.Config.SuperVanishPermissionIdentifier))
        {
            if (!sender.HasPermission(VanishPlugin.Instance.Config.VanishPermissionIdentifier) &&
                !sender.HasPermission(VanishPlugin.Instance.Config.SuperVanishPermissionIdentifier))
            {
                response = "You don't have permission to use this command.";
                return false;
            }
        }

        var player = Player.Get(sender);
        if (player != null)
        {
            var vanishMode = player.UserId.GetUserVanishMode();
            if (vanishMode == VanishMode.None)
            {
                response = "You must be in vanish to use this command.";
                return false;
            }

            bool isInVanishReveal = VanishManager.IsInVanishReveal(player.UserId);
            VanishManager.SetVanishReveal(player.UserId, !isInVanishReveal);
            if (!isInVanishReveal)
            {
                response = "You are now temporarily revealed to all players.";
            }
            else
            {
                response = "You are no longer revealed to all players.";
            }
            VanishManager.UpdateAllVanished();

            return true;
        }

        response = "Unknown error occurred!";
        return false;
    }
}