using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp096Events;
using LabApi.Events.Arguments.Scp173Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;
using Vanish.Enums;
using Vanish.Managers;
using Vanish.Utilities;

namespace Vanish.Modules;

internal sealed class EventsHandler : CustomEventsHandler
{
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnServerRoundStarted()
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnServerRoundEnded(RoundEndedEventArgs ev)
    {
        VanishManager.UpdateAllVanished();
    }

    public override void OnPlayerValidatedVisibility(PlayerValidatedVisibilityEventArgs ev)
    {
        if (ev.Player.ReferenceHub.IsNorthwoodStaffOrGlobalRA())
            return;

        if (ev.Player.UserId.GetUserVanishMode() < ev.Target.UserId.GetUserVanishMode())
        {
            ev.IsVisible = false;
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
