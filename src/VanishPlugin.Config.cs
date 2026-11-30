namespace Vanish;

internal partial class VanishPlugin
{
    public sealed class VanishConfig
    {
        public string VanishPermissionIdentifier { get; set; } = "d1gq.vanishplugin.vanish";
        public string SuperVanishPermissionIdentifier { get; set; } = "d1gq.vanishplugin.supervanish";
        public string[] VanishCommandAliases { get; set; } = ["vanish", "v"];
        public string[] SuperVanishCommandAliases { get; set; } = ["supervanish", "sv"];
        public string[] VanishRevealCommandAliases { get; set; } = ["vanishreveal", "vr"];
    }
}
