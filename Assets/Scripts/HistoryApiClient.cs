using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class HistoryApiClient : MonoBehaviour
{
    [Tooltip("e.g. https://yourserver.com")]
    public string baseUrl;

    /// <summary>
    /// Fetches history from /history?sessionId=…&scope=…
    /// </summary>
    public IEnumerator FetchHistory(
        string sessionId,
        string scope,          // "session" or "allTime"
        string npcId,          // optional, URI-encode if non-null
        Action<HistoryResponse> onSuccess,
        Action<string>         onError
    ) {
        var url = $"{baseUrl}/history?sessionId={UnityWebRequest.EscapeURL(sessionId)}&scope={scope}";
        if (!string.IsNullOrEmpty(npcId))
            url += "&npcId=" + UnityWebRequest.EscapeURL(npcId);

        using var req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success) {
            onError?.Invoke($"HTTP {req.responseCode}: {req.error}");
            yield break;
        }

        try {
            var json = req.downloadHandler.text;
            var resp = JsonUtility.FromJson<HistoryResponse>(json);
            onSuccess?.Invoke(resp);
        }
        catch (Exception e) {
            onError?.Invoke("JSON parse error: " + e.Message);
        }
    }
}
