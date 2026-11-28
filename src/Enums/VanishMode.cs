namespace Vanish.Enums;

/// <summary>
/// Represents the vanish state of a player.
/// </summary>
internal enum VanishMode
{
    /// <summary>
    /// The player is visible to others.
    /// </summary>
    None,

    /// <summary>
    /// The player is invisible but still appears online.
    /// </summary>
    Vanish,

    /// <summary>
    /// The player is invisible and no longer appears online.
    /// </summary>
    SuperVanish
}