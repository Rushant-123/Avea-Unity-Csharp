using UnityEngine;

/// <summary>
/// Ensures that a ConfigSO asset exists in Resources/Config/.
/// This script runs in edit mode to create the asset if missing.
/// </summary>
[ExecuteInEditMode]
public class ConfigInitializer : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeConfig()
    {
        // Try to load existing config
        ConfigSO config = Resources.Load<ConfigSO>("Config/Config");

        if (config == null)
        {
            // Create new config asset
            config = ScriptableObject.CreateInstance<ConfigSO>();

            // In a real scenario, you'd save this to disk, but we can't do that from runtime
            // Instead, we'll log an error and let the user know they need to create it manually
            Debug.LogError("ConfigSO: No config asset found at Resources/Config/Config.asset. " +
                          "Please create one via: Assets > Create > Pokemon Website > Config, " +
                          "then move it to Assets/Resources/Config/Config.asset");
        }
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Pokemon Website/Create Config Asset")]
    private static void CreateConfigAsset()
    {
        // Create the config directory if it doesn't exist
        string configDir = "Assets/Resources/Config";
        if (!System.IO.Directory.Exists(configDir))
        {
            System.IO.Directory.CreateDirectory(configDir);
        }

        // Create the config asset
        ConfigSO config = ScriptableObject.CreateInstance<ConfigSO>();
        string assetPath = configDir + "/Config.asset";
        UnityEditor.AssetDatabase.CreateAsset(config, assetPath);
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();

        Debug.Log("Config asset created at: " + assetPath);
    }
#endif
}
