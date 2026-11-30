using HarmonyLib;
using LabApi.Features.Wrappers;
using Mirror;
using PlayerRoles;
using Vanish.Managers;
using Vanish.Utilities;

namespace Vanish.Patches.Server.RoleSystem;

[HarmonyPatch]
internal class SyncRolePatch
{
    [HarmonyPatch(typeof(RoleSyncInfo), MethodType.Constructor, [typeof(ReferenceHub), typeof(RoleTypeId), typeof(ReferenceHub), typeof(NetworkWriter)])]
    [HarmonyPrefix]
    private static void RoleSyncInfo_Constructor_Prefix(ReferenceHub target, ref RoleTypeId role, ReferenceHub receiver)
    {
        // Never spoof the target's own role to themselves.
        if (receiver == target)
            return;

        if (Round.IsRoundStarted)
        {
            var receiverPlayer = Player.Get(receiver);
            var targetPlayer = Player.Get(target);
            if (receiverPlayer != null && targetPlayer != null)
            {
                if (VanishManager.IsInVanishReveal(targetPlayer.UserId))
                    return;

                // Staff with global RA always see the real role.
                if (receiverPlayer.ReferenceHub.IsNorthwoodStaffOrGlobalRA())
                    return;

                // If the receiver's vanish mode is lower than the target's, hide the real role.
                if (receiverPlayer.UserId.GetUserVanishMode() < targetPlayer.UserId.GetUserVanishMode())
                {
                    role = RoleTypeId.Spectator;
                }
            }
        }
    }
}