using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class NPCApiClient : MonoBehaviour
{
    public static NPCApiClient Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    [Serializable]
    private class NpcTurnRequest
    {
        public string sessionId;
        public string npcId;
        public string playerUtterance;
        public bool   stream;
    }

    /// <summary>
    /// Streams an NPC turn.  
    /// onDelta    ⇒ each new chunk of text as it arrives  
    /// onComplete ⇒ when the stream finishes  
    /// onError    ⇒ if the request fails
    /// </summary>
    public IEnumerator StreamNpcTurn(
        string sessionId,
        string npcId,
        string playerUtterance,
        Action<string> onDelta,
        Action onComplete = null,
        Action<string> onError = null
    )
    {
        // 1) persist player's line locally
        ChatHistoryManager.Instance.AddEntry("player", playerUtterance);

        // 2) build a proper payload
        var req = new NpcTurnRequest {
            sessionId       = sessionId,
            npcId           = npcId,
            playerUtterance = playerUtterance,
            stream          = true
        };
        string json = JsonUtility.ToJson(req);
        Debug.Log($"[NPC API] POST {ConfigSO.Instance.npcApiUrl}/npc/turn\n{json}");

        // 3) fire off UnityWebRequest
        using var uwr = new UnityWebRequest($"{ConfigSO.Instance.npcApiUrl}/npc/turn", "POST");
        byte[] bodyRaw      = System.Text.Encoding.UTF8.GetBytes(json);
        uwr.uploadHandler   = new UploadHandlerRaw(bodyRaw);
        uwr.downloadHandler = new DownloadHandlerBuffer();
        uwr.SetRequestHeader("Content-Type", "application/json");
        uwr.SendWebRequest();

        int prevLength   = 0;
        string fullReply = "";

        // 4) read streaming chunks as they arrive
        while (!uwr.isDone)
        {
            var text = uwr.downloadHandler.text;
            if (text.Length > prevLength)
            {
                var delta = text.Substring(prevLength);
                onDelta?.Invoke(delta);
                fullReply += delta;
                prevLength = text.Length;
            }
            yield return null;
        }

        // 5) on complete or error
        if (uwr.result == UnityWebRequest.Result.Success)
        {
            // any remaining
            var text = uwr.downloadHandler.text;
            if (text.Length > prevLength)
            {
                var delta = text.Substring(prevLength);
                onDelta?.Invoke(delta);
                fullReply += delta;
            }

            // persist NPC’s reply locally
            ChatHistoryManager.Instance.AddEntry(npcId, fullReply);
            onComplete?.Invoke();
        }
        else
        {
            Debug.LogError($"[NPC API] Error {uwr.responseCode}: {uwr.error}");
            onError?.Invoke(uwr.error);
        }
    }
}
