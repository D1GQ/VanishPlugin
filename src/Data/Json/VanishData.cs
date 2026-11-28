using Vanish.Enums;

namespace Vanish.Data.Json;

/// <summary>
/// Persisted vanish state, tracking which users are currently vanished or super-vanished.
/// </summary>
internal sealed class VanishData : JsonObject
{
    /// <summary>
    /// Gets or sets the user IDs currently in normal vanish mode.
    /// </summary>
    public List<string> Vanished { get; set; } = [];

    /// <summary>
    /// Gets or sets the user IDs currently in super vanish mode.
    /// </summary>
    public List<string> SuperVanished { get; set; } = [];

    /// <summary>
    /// Sets the vanish mode for the specified user, moving them between the vanish and
    /// super-vanish lists as needed.
    /// </summary>
    /// <param name="userID">The user ID to update.</param>
    /// <param name="vanishMode">The vanish mode to apply.</param>
    internal void SetUserVanishMode(string userID, VanishMode vanishMode)
    {
        switch (vanishMode)
        {
            case VanishMode.None:
                Vanished.Remove(userID);
                SuperVanished.Remove(userID);
                break;
            case VanishMode.Vanish:
                Vanished.Add(userID);
                SuperVanished.Remove(userID);
                break;
            case VanishMode.SuperVanish:
                SuperVanished.Add(userID);
                Vanished.Remove(userID);
                break;
        }
    }

    /// <summary>
    /// Gets the current vanish mode for the specified user, with super-vanish taking precedence.
    /// </summary>
    /// <param name="userID">The user ID to query.</param>
    /// <returns>The user's vanish mode, or <see cref="VanishMode.None"/> if not vanished.</returns>
    internal VanishMode GetVanishMode(string userID)
    {
        if (SuperVanished.Contains(userID))
        {
            return VanishMode.SuperVanish;
        }

        if (Vanished.Contains(userID))
        {
            return VanishMode.Vanish;
        }

        return VanishMode.None;
    }
}