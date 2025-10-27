using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ChatEntry
{
    public string speaker;
    public string text;
    public long   timestamp;
}

[Serializable]
public class ChatLog
{
    public List<ChatEntry> entries = new List<ChatEntry>();
}

public class ChatHistoryManager : MonoBehaviour
{
    // ─── NEW: event raised whenever a new entry is added ───────────────
    public static event Action<ChatEntry> OnEntryAdded;
    // ────────────────────────────────────────────────────────────────────

    public static ChatHistoryManager Instance { get; private set; }
    public string SessionId { get; private set; }

    ChatLog log = new ChatLog();

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>
    /// Call this once (after you have a sessionId from /auth/login or /auth/register).
    /// </summary>
    public void Initialize(string sessionId)
    {
        SessionId = sessionId;
        Load();
    }

    /// <summary>
    /// Add a new line (player or NPC) and immediately save to disk.
    /// Also fires OnEntryAdded so UI can update in real time.
    /// </summary>
    public void AddEntry(string speaker, string text)
    {
        var entry = new ChatEntry {
            speaker   = speaker,
            text      = text,
            timestamp = DateTime.UtcNow.Ticks
        };

        log.entries.Add(entry);
        Save();

        // ─── NEW: notify subscribers immediately ─────────────────────────
        OnEntryAdded?.Invoke(entry);
        // ────────────────────────────────────────────────────────────────
    }

    /// <summary>
    /// Get the entire conversation so far.
    /// </summary>
    public IReadOnlyList<ChatEntry> GetHistory() => log.entries;

    /// <summary>
    /// Expose the full list for trimming or display.
    /// </summary>
    public IReadOnlyList<ChatEntry> Entries => log.entries;

    /// <summary>
    /// Remove the oldest entry (useful for capping history size).
    /// </summary>
    public void RemoveOldestEntry()
    {
        if (log.entries.Count > 0)
        {
            log.entries.RemoveAt(0);
            Save();
        }
    }

    void Save()
    {
        if (string.IsNullOrEmpty(SessionId)) return;
        var path = Path.Combine(Application.persistentDataPath, SessionId + ".json");
        File.WriteAllText(path, JsonUtility.ToJson(log, prettyPrint: true));
    }

    void Load()
    {
        log = new ChatLog();
        var path = Path.Combine(Application.persistentDataPath, SessionId + ".json");
        if (File.Exists(path))
        {
            var json   = File.ReadAllText(path);
            var loaded = JsonUtility.FromJson<ChatLog>(json);
            if (loaded != null) log = loaded;
        }
    }
}
