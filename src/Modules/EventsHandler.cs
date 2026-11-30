using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp096Events;
using LabApi.Events.Arguments.Scp173Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;
using Vanish.Enums;
using Vanish.Managers;
using Vanish.Utilities;
using VoiceChat;

namespace Vanish.Modules;

internal sealed class EventsHandler : CustomEventsHandler
{
    public override void OnServerRoundStarted()
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnServerRoundEnded(RoundEndedEventArgs ev)
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnPlayerLeft(PlayerLeftEventArgs ev)
    {
        VanishManager.SetVanishReveal(ev.Player.UserId, false);
    }

    public override void OnPlayerRaPlayerListAddingPlayer(PlayerRaPlayerListAddingPlayerEventArgs ev)
    {
        if (VanishManager.IsInVanishReveal(ev.Target.UserId))
            return;

        switch (ev.Target.UserId.GetUserVanishMode())
        {
            case VanishMode.SuperVanish:
                {
                    if (ev.Player.Nickname.Length < 7)
                        ev.Body += " [SuperVanish]";
                    else
                        ev.Body += " [SV]";
                }
                break;
            case VanishMode.Vanish:
                if (ev.Player.Nickname.Length < 12)
                    ev.Body += " [Vanish]";
                else
                    ev.Body += " [V]";
                break;
        }
    }

    public override void OnPlayerValidatedVisibility(PlayerValidatedVisibilityEventArgs ev)
    {
        if (VanishManager.IsInVanishReveal(ev.Target.UserId))
            return;

        if (ev.Player.ReferenceHub.IsNorthwoodStaffOrGlobalRA())
            return;

        if (ev.Player.UserId.GetUserVanishMode() < ev.Target.UserId.GetUserVanishMode())
        {
            ev.IsVisible = false;
        }
    }

    public override void OnPlayerReceivingVoiceMessage(PlayerReceivingVoiceMessageEventArgs ev)
    {
        if (VanishManager.IsInVanishReveal(ev.Sender.UserId))
            return;

        // Check the speaker's vanish mode; only relevant if they're actually vanished.
        var speakerMode = ev.Sender.UserId.GetUserVanishMode();
        if (speakerMode != VanishMode.None)
        {
            // Allowed if the receiver is vanished at an equal/higher mode, or is staff with global RA.
            if (ev.Player.UserId.GetUserVanishMode() >= speakerMode || ev.Player.ReferenceHub.IsNorthwoodStaffOrGlobalRA())
            {
                ev.Message.Channel = VoiceChatChannel.Proximity;
            }
            else
            {
                // Otherwise the vanished speaker is not heard.
                ev.Message.Channel = VoiceChatChannel.None;
            }
        }
    }

    public override void OnPlayerTogglingNoclip(PlayerTogglingNoclipEventArgs ev)
    {
        if (ev.IsAllowed == false)
        {
            if (ev.Player.UserId.GetUserVanishMode() != VanishMode.None)
            {
                ev.IsAllowed = true;
            }
        }
    }

    public override void OnPlayerHurting(PlayerHurtingEventArgs ev)
    {
        if (ev.Player.UserId.GetUserVanishMode() != VanishMode.None)
        {
            ev.IsAllowed = false;
        }
    }

    public override void OnPlayerDying(PlayerDyingEventArgs ev)
    {
        if (ev.Player.UserId.GetUserVanishMode() != VanishMode.None)
        {
            ev.IsAllowed = false;
        }
    }

    public override void OnScp096AddingTarget(Scp096AddingTargetEventArgs ev)
    {
        if (ev.Target.UserId.GetUserVanishMode() != VanishMode.None)
        {
            ev.IsAllowed = false;
        }
    }

    public override void OnScp173AddingObserver(Scp173AddingObserverEventArgs ev)
    {
        if (ev.Target.UserId.GetUserVanishMode() != VanishMode.None)
        {
            ev.IsAllowed = false;
        }
    }
}