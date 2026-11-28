using Mirror;

namespace Vanish.Utilities;

/// <summary>
/// Extension methods for <see cref="NetworkBehaviour"/> providing server-side helpers
/// to hide, show, and respawn networked objects on a per-connection basis.
/// </summary>
internal static class MirrorUtils
{
    /// <summary>
    /// Hides the target's <see cref="NetworkIdentity"/> from the specified viewer connection,
    /// so the client stops observing it until <see cref="ShowTo"/> is called.
    /// </summary>
    /// <param name="target">The network behaviour whose identity should be hidden.</param>
    /// <param name="viewer">The connection to hide the object from.</param>
    internal static void HideFrom(this NetworkBehaviour target, NetworkConnectionToClient viewer)
    {
        if (!NetworkServer.active)
            return;

        NetworkServer.HideForConnection(target.netIdentity, viewer);
    }

    /// <summary>
    /// Shows the target's <see cref="NetworkIdentity"/> to the specified viewer connection,
    /// re-revealing an object previously hidden via <see cref="HideFrom"/>.
    /// </summary>
    /// <param name="target">The network behaviour whose identity should be shown.</param>
    /// <param name="viewer">The connection to show the object to.</param>
    internal static void ShowTo(this NetworkBehaviour target, NetworkConnectionToClient viewer)
    {
        if (!NetworkServer.active)
            return;

        NetworkServer.ShowForConnection(target.netIdentity, viewer);
    }

    /// <summary>
    /// Re shows the target's <see cref="NetworkIdentity"/> to all of its current observers,
    /// optionally skipping the connections listed in <paramref name="ignore"/>.
    /// </summary>
    /// <param name="networkBehaviour">The network behaviour to respawn for its observers.</param>
    /// <param name="ignore">Connections that should be skipped when re-showing the object.</param>
    internal static void Respawn(this NetworkBehaviour networkBehaviour, params NetworkConnectionToClient[] ignore)
    {
        if (!NetworkServer.active)
            return;

        if (networkBehaviour.netId == 0)
        {
            NetworkServer.Spawn(networkBehaviour.netIdentity.gameObject, networkBehaviour.netIdentity.connectionToServer);
            return;
        }

        foreach (var conn in networkBehaviour.netIdentity.observers.Values)
        {
            if (ignore.Contains(conn))
                continue;

            NetworkServer.SendSpawnMessage(networkBehaviour.netIdentity, conn);
        }
    }
}