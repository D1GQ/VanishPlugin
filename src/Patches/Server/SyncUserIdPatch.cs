using CentralAuth;
using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using Vanish.Utilities;

namespace Vanish.Patches.Server;

[HarmonyPatch]
internal static class SyncUserIdPatch
{
    private const string DummyId = "ID_Dummy";

    private static readonly FieldInfo SyncedUserIdField =
        AccessTools.Field(typeof(PlayerAuthenticationManager), nameof(PlayerAuthenticationManager.SyncedUserId));

    private static readonly MethodInfo SyncedUserIdInjection =
        AccessTools.Method(typeof(SyncUserIdPatch), nameof(GetSyncedUserId));

    [HarmonyPatch(typeof(PlayerAuthenticationManager), nameof(PlayerAuthenticationManager.SerializeSyncVars))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> SerializeSyncVars_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.LoadsField(SyncedUserIdField))
            {
                yield return new CodeInstruction(OpCodes.Call, SyncedUserIdInjection);
                continue;
            }

            yield return instruction;
        }
    }

    private static string GetSyncedUserId(PlayerAuthenticationManager manager)
    {
        string real = manager.SyncedUserId;

        string? userId = manager.UserId;
        if (!string.IsNullOrEmpty(userId) && userId.GetUserVanishMode() == Enums.VanishMode.SuperVanish)
            return DummyId;

        return real;
    }
}