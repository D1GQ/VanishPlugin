using LabApi.Loader;
using Vanish.Data.Json;

namespace Vanish.Data;

/// <summary>
/// Handles loading and saving data.
/// </summary>
internal static class DataManager
{
    /// <summary>
    /// Gets the directory that contains the plugin's data files.
    /// </summary>
    private static string RootDataPath => Path.GetDirectoryName(VanishPlugin.Instance.GetConfigPath(VanishPlugin.Instance.ConfigFileName));

    /// <summary>
    /// Gets the full path to the vanish data JSON file.
    /// </summary>
    private static string VanishDataPath => Path.Combine(RootDataPath, "VanishData.json");

    /// <summary>
    /// The data instance.
    /// </summary>
    internal static readonly VanishData VanishData = new();

    /// <summary>
    /// Initializes the data manager by loading persisted vanish data from disk.
    /// </summary>
    internal static void Initialize()
    {
        LoadVanishData();
    }

    /// <summary>
    /// Loads vanish data from <see cref="VanishDataPath"/>, creating the directory and file
    /// (with current defaults) if they don't already exist.
    /// </summary>
    internal static void LoadVanishData()
    {
        if (!Directory.Exists(RootDataPath))
        {
            Directory.CreateDirectory(RootDataPath);
        }

        if (File.Exists(VanishDataPath))
        {
            string vanishDataJson = File.ReadAllText(VanishDataPath);
            if (vanishDataJson != string.Empty)
            {
                VanishData.Deserialize(vanishDataJson);
            }
            else
            {
                File.WriteAllText(VanishDataPath, VanishData.Serialize());
            }
        }
        else
        {
            File.WriteAllText(VanishDataPath, VanishData.Serialize());
        }
    }

    /// <summary>
    /// Serializes and writes the current <see cref="VanishData"/> to <see cref="VanishDataPath"/>.
    /// </summary>
    internal static void SaveVanishData()
    {
        File.WriteAllText(VanishDataPath, VanishData.Serialize());
    }
}