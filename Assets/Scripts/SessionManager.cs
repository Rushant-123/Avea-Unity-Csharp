using UnityEngine;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }
    public string SessionId { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Call this once you have a sessionId from the server.
    /// </summary>
    public void SetSession(string id)
    {
        SessionId = id;
        Debug.Log($"[SessionManager] SessionId set to '{id}'");
    }
}
