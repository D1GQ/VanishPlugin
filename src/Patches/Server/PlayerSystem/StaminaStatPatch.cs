using HarmonyLib;
using LabApi.Features.Wrappers;
using PlayerStatsSystem;
using Vanish.Enums;
using Vanish.Utilities;

namespace Vanish.Patches.Server.PlayerSystem;

[HarmonyPatch]
internal static class StaminaStatPatch
{
    [HarmonyPatch(typeof(SyncedStatBase), nameof(SyncedStatBase.CurValue), MethodType.Setter)]
    [HarmonyPrefix]
    private static void SyncedStatBase_CurValue_Prefix(SyncedStatBase __instance, ref float value)
    {
        if (__instance is not StaminaStat)
            return;

        var player = Player.Get(__instance.Hub);
        if (player != null && player.UserId.GetUserVanishMode() != VanishMode.None)
            value = __instance.MaxValue;
    }
}