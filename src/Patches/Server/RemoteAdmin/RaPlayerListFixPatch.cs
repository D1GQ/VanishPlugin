using HarmonyLib;
using LabApi.Features.Wrappers;
using RemoteAdmin.Communication;
using System.Reflection;
using System.Reflection.Emit;
using Vanish.Utilities;

namespace Vanish.Patches.Server.RemoteAdmin;

[HarmonyPatch]
internal static class RaPlayerListFixPatch
{
    private static readonly MethodInfo CombinedNameGetterInstruction =
        AccessTools.PropertyGetter(typeof(NicknameSync), nameof(NicknameSync.CombinedName));

    private static readonly MethodInfo GetNameInjection =
        AccessTools.Method(typeof(RaPlayerListFixPatch), nameof(GetName));

    private static readonly MethodInfo IsDummyInstruction =
        AccessTools.PropertyGetter(typeof(ReferenceHub), nameof(ReferenceHub.IsDummy));

    private static readonly MethodInfo IsDummyInjection =
        AccessTools.Method(typeof(RaPlayerListFixPatch), nameof(IsDummy));

    [HarmonyPatch(typeof(RaPlayerList), nameof(RaPlayerList.ReceiveData), [typeof(CommandSender), typeof(string)])]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> RaPlayerList_ReceiveData_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(CombinedNameGetterInstruction))
            {
                yield return new CodeInstruction(OpCodes.Call, GetNameInjection);
                continue;
            }

            yield return instruction;
        }
    }

    [HarmonyPatch(typeof(RaPlayerList), nameof(RaPlayerList.GetPrefix))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> RaPlayerList_GetPrefix_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(IsDummyInstruction))
            {
                yield return new CodeInstruction(OpCodes.Call, IsDummyInjection);
                continue;
            }

            yield return instruction;
        }
    }

    private static bool IsDummy(ReferenceHub hub)
    {
        var player = Player.Get(hub);
        if (player != null && player.UserId.GetUserVanishMode() == Enums.VanishMode.SuperVanish)
        {
            return false;
        }

        return hub.IsDummy;
    }

    private static string GetName(NicknameSync sync)
    {
        var player = Player.Get(sync._hub);
        if (player != null)
        {
            if (player.UserId.GetUserVanishMode() == Enums.VanishMode.SuperVanish)
            {
                return sync.CombinedName + " [SuperVanish]";
            }
            else if (player.UserId.GetUserVanishMode() == Enums.VanishMode.Vanish)
            {
                return sync.CombinedName + " [Vanish]";
            }
        }

        return sync.CombinedName;
    }
}