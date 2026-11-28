using Vanish.Data;
using Vanish.Enums;

namespace Vanish.Utilities;

/// <summary>
/// General-purpose extension methods used throughout the plugin, covering vanish-mode
/// lookups and staff/permission checks.
/// </summary>
internal static class Utils
{
    /// <summary>
    /// Gets the <see cref="VanishMode"/> configured for the specified user.
    /// </summary>
    /// <param name="userID">The user ID to look up.</param>
    /// <returns>The vanish mode associated with the user.</returns>
    internal static VanishMode GetUserVanishMode(this string userID)
    {
        return DataManager.VanishData.GetVanishMode(userID);
    }

    /// <summary>
    /// Determines whether the given player is a Northwood staff member or has global
    /// Remote Admin access.
    /// </summary>
    /// <param name="referenceHub">The player to check.</param>
    /// <returns><c>true</c> if the player is Northwood staff or has global RA; otherwise <c>false</c>.</returns>
    internal static bool IsNorthwoodStaffOrGlobalRA(this ReferenceHub referenceHub)
    {
        return referenceHub.authManager.NorthwoodStaff || referenceHub.authManager.RemoteAdminGlobalAccess;
    }
}