using HarmonyLib;
using LabApi.Features.Wrappers;
using PlayerRoles.RoleAssign;
using Vanish.Utilities;

namespace Vanish.Patches.Server.RoleSystem;

[HarmonyPatch]
internal static class RoleAssignerPatch
{
    [HarmonyPatch(typeof(RoleAssigner), nameof(RoleAssigner.CheckPlayer))]
    [HarmonyPostfix]
    private static void RoleAssigner_CheckPlayer_Postfix(ReferenceHub hub, ref bool __result)
    {
        // If the assigner already rejected the player, nothing to do.
        if (!__result)
            return;

        var player = Player.Get(hub);
        if (player == null)
            return;

        // Vanished players should never be eligible for assignment.
        if (player.UserId.GetUserVanishMode() != Enums.VanishMode.None)
        {
            __result = false;
        }
    }

    [HarmonyPatch(typeof(RoleAssigner), nameof(RoleAssigner.OnRoundStarted))]
    [HarmonyPostfix]
    private static void RoleAssigner_OnRoundStarted_Postfix()
    {
        var players = Player.GetAll();
        foreach (var player in players)
        {
            // Force vanished players into Tutorial once roles are assigned.
            if (player.UserId.GetUserVanishMode() != Enums.VanishMode.None)
            {
                player.SetRole(PlayerRoles.RoleTypeId.Tutorial);
            }
        }
    }
}