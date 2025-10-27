using UnityEngine;

/// <summary>
/// Configuration ScriptableObject for API endpoints and other app settings.
/// Create an instance via: Assets > Create > Pokemon Website > Config
/// </summary>
[CreateAssetMenu(fileName = "Config", menuName = "Pokemon Website/Config", order = 1)]
public class ConfigSO : ScriptableObject
{
    [Header("API Endpoints")]
    [Tooltip("Base URL for authentication endpoints (login/register)")]
    public string authApiUrl = "https://api.avea.world";

    [Tooltip("Base URL for NPC interaction endpoints")]
    public string npcApiUrl = "https://api.avea.world";

    [Tooltip("Base URL for history endpoints")]
    public string historyApiUrl = "https://api.avea.world";

    [Header("Other Settings")]
    [Tooltip("Default scene to load after successful authentication")]
    public string defaultGameSceneName = "GameScene";

    // Singleton pattern for easy access
    private static ConfigSO _instance;
    public static ConfigSO Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<ConfigSO>("Config/Config");
                if (_instance == null)
                {
                    Debug.LogError("ConfigSO: Could not find Config asset in Resources/Config/Config.asset. Please create it via Assets > Create > Pokemon Website > Config");
                }
            }
            return _instance;
        }
    }
}
