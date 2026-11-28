using HarmonyLib;
using LabApi.Features.Wrappers;
using PlayerRoles.PlayableScps;
using PlayerRoles.PlayableScps.Scp079;
using PlayerRoles.PlayableScps.Scp939;
using PlayerRoles.Spectating;
using PlayerRoles.Voice;
using Vanish.Enums;
using Vanish.Utilities;
using VoiceChat;

namespace Vanish.Patches.Server;

[HarmonyPatch]
internal class VanishedVoiceReceivePatch
{
    [HarmonyPatch(typeof(StandardVoiceModule), nameof(HumanVoiceModule.ValidateReceive))]
    [HarmonyPostfix]
    private static void StandardVoiceModulee_ValidateReceive_Postfix(HumanVoiceModule __instance, ReferenceHub speaker, ref VoiceChatChannel __result)
    {
        var receiver = __instance.Owner;
        if (receiver == null) return;

        var receiverPlayer = Player.Get(receiver);
        var speakerPlayer = Player.Get(speaker);

        if (receiverPlayer != null && speakerPlayer != null)
        {
            // Check the speaker's vanish mode; only relevant if they're actually vanished.
            var speakerMode = speakerPlayer.UserId.GetUserVanishMode();
            if (speakerMode != VanishMode.None)
            {
                // Allowed if the receiver is vanished at an equal/higher mode, or is staff with global RA.
                if (receiverPlayer.UserId.GetUserVanishMode() >= speakerMode || receiverPlayer.ReferenceHub.IsNorthwoodStaffOrGlobalRA())
                {
                    __result = VoiceChatChannel.Proximity;
                }
                else
                {
                    // Otherwise the vanished speaker is not heard.
                    __result = VoiceChatChannel.None;
                }
            }
        }
    }

    // Spectators
    [HarmonyPatch(typeof(SpectatorVoiceModule), nameof(SpectatorVoiceModule.ValidateReceive))]
    [HarmonyPatch(typeof(OverwatchVoiceModule), nameof(OverwatchVoiceModule.ValidateReceive))]
    [HarmonyPatch(typeof(LobbyVoiceModule), nameof(LobbyVoiceModule.ValidateReceive))]
    // SCPs
    [HarmonyPatch(typeof(HumanVoiceModule), nameof(HumanVoiceModule.ValidateReceive))]
    [HarmonyPatch(typeof(StandardScpVoiceModule), nameof(StandardScpVoiceModule.ValidateReceive))]
    [HarmonyPatch(typeof(Scp079VoiceModule), nameof(Scp079VoiceModule.ValidateReceive))]
    [HarmonyPatch(typeof(Scp939VoiceModule), nameof(Scp939VoiceModule.ValidateReceive))]
    [HarmonyPostfix]
    private static void Bulk_ValidateReceive_Postfix(ReferenceHub speaker, ref VoiceChatChannel __result)
    {
        var speakerPlayer = Player.Get(speaker);

        // If the speaker is vanished, mute them on every non human voice module.
        if (speakerPlayer != null && speakerPlayer.UserId.GetUserVanishMode() != VanishMode.None)
        {
            __result = VoiceChatChannel.None;
        }
    }
}