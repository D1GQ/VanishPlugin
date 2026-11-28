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

                    player.SendHint("You are in Super Vanish", float.MaxValue);
                    player.SendHitMarker(0);
                }
                break;
            case VanishMode.Vanish:
                {
                    if (player.Role is not (RoleTypeId.None or RoleTypeId.Tutorial))
                    {
                        player.SetRole(RoleTypeId.Tutorial);
                    }

                    player.SendHint("You are in Vanish", float.MaxValue);
                    player.SendHitMarker(0);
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