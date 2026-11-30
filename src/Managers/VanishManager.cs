using LabApi.Features.Wrappers;
using Mirror;
using PlayerRoles;
using PlayerRoles.FirstPersonControl.NetworkMessages;
using Vanish.Enums;
using Vanish.Utilities;

namespace Vanish.Managers;

/// <summary>
/// Manages applying vanish state to players, including role overrides, player list hiding,
/// hints, and resyncing role information to other clients.
/// </summary>
internal static class VanishManager
{
    /// <summary>
    /// Stores the user IDs of players who are permitted to see vanished players.
    /// </summary>
    private static readonly HashSet<string> VanishReveal = [];

    /// <summary>
    /// Enables or disables the vanish reveal permission for the specified user.
    /// </summary>
    /// <param name="userId">The user ID of the player to update.</param>
    /// <param name="enabled">Whether the user should be able to reveal vanished players.</param>
    internal static void SetVanishReveal(string userId, bool enabled)
    {
        if (enabled)
        {
            VanishReveal.Add(userId);
        }
        else
        {
            VanishReveal.Remove(userId);
        }
    }

    /// <summary>
    /// Determines whether the specified user has permission to see vanished players.
    /// </summary>
    /// <param name="userId">The user ID of the player to check.</param>
    /// <returns><c>true</c> if the user is in the vanish reveal list; otherwise, <c>false</c>.</returns>
    internal static bool IsInVanishReveal(string userId)
    {
        return VanishReveal.Contains(userId);
    }

    /// <summary>
    /// Reapplies vanish behavior to every player and resyncs role info between all players
    /// so visibility reflects the current vanish modes.
    /// </summary>
    internal static void UpdateAllVanished()
    {
        var players = Player.GetAll();
        foreach (var player in players)
        {
            UpdateVanished(player, player.UserId.GetUserVanishMode());

            // During an active round, resend role sync info so clients update visibility.
            if (Round.IsRoundStarted)
            {
                foreach (var target in players)
                {
                    if (player == target)
                        continue;

                    var roleType = FpcServerPositionDistributor.GetVisibleRole(target.ReferenceHub, player.ReferenceHub);
                    NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
                    RoleTypeId? roleTypeOverride = FpcServerPositionDistributor.InvokeRoleSyncEvent(player.ReferenceHub, target.ReferenceHub, roleType, networkWriterPooled);
                    if (roleTypeOverride != null)
                    {
                        roleType = roleTypeOverride.Value;
                    }

                    target.ReferenceHub.connectionToClient.Send(new RoleSyncInfo(player.ReferenceHub, roleType, target.ReferenceHub, networkWriterPooled));
                    target.ReferenceHub.roleManager.PreviouslySentRole[target.ReferenceHub.netId] = roleType;
                    NetworkWriterPool.Return(networkWriterPooled);
                }
            }
        }
    }

    /// <summary>
    /// Applies the given vanish mode to a player: updates auth/server role sync, player list
    /// visibility, role, and the persistent hint shown while vanished.
    /// </summary>
    /// <param name="player">The player to update.</param>
    /// <param name="vanishMode">The vanish mode to apply.</param>
    private static void UpdateVanished(Player player, VanishMode vanishMode)
    {
        string postfix = string.Empty;
        switch (vanishMode)
        {
            case VanishMode.SuperVanish:
                {
                    player.ReferenceHub.authManager.Respawn();
                    player.ReferenceHub.serverRoles.HideFromPlayerList = true;
                    player.ReferenceHub.serverRoles.Respawn();

                    if (player.Role is not (RoleTypeId.None or RoleTypeId.Tutorial))
                    {
                        player.SetRole(RoleTypeId.Tutorial);
                    }

                    if (IsInVanishReveal(player.UserId))
                    {
                        postfix = "\n[Revealed]";
                    }

                    player.SendHint("You are in Super Vanish" + postfix, float.MaxValue);
                }
                break;
            case VanishMode.Vanish:
                {
                    if (player.Role is not (RoleTypeId.None or RoleTypeId.Tutorial))
                    {
                        player.SetRole(RoleTypeId.Tutorial);
                    }

                    if (IsInVanishReveal(player.UserId))
                    {
                        postfix = "\n[Revealed]";
                    }

                    player.SendHint("You are in Vanish" + postfix, float.MaxValue);
                }
                break;
            case VanishMode.None:
                {
                    player.ReferenceHub.authManager.Respawn();
                    player.ReferenceHub.serverRoles.HideFromPlayerList = false;
                    player.ReferenceHub.serverRoles.Respawn();

                    player.SendHint("", 1f);
                }
                break;
        }
    }
}