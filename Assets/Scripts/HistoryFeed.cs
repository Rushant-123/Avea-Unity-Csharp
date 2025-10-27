using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;
using UnityEngine.UI;    // for ScrollRect
using System.Text;

[RequireComponent(typeof(RectTransform))]
public class HistoryFeed : MonoBehaviour
{
    [Header("API")]
    // History endpoint is now configured via ConfigSO

    [Header("UI")]
    [Tooltip("Drag your single TextMeshProUGUI (HistoryText) here")]
    [SerializeField] TMP_Text historyText = null;

    [Tooltip("Drag the HistoryPanel's RectTransform here (the green overlay)")]
    [SerializeField] RectTransform panelRT = null;

    [Header("Layout")]
    [Tooltip("Height of your dialogue box (bottom inset)")]
    [SerializeField] float dialogueHeight = 263f;
    [Tooltip("Left/right margin on the text field")]
    [SerializeField] float sideMargin     = 100f;

    [Header("Options")]
    [Tooltip("Keep only the most recent N messages")]
    [SerializeField] int maxMessages = 500;

    [Header("Scroll Settings")]
    [Tooltip("Scroll sensitivity for mouse wheel")]
    [SerializeField] float wheelScrollSensitivity = 0.1f;
    [Tooltip("Scroll speed for Up/Down arrows")]
    [SerializeField] float arrowScrollSpeed = 1f;

    // runtime
    private ScrollRect scrollRect;
     // *** LOADING ANIMATION ***
    private Coroutine loadingAnimation;


    void Start()
    {
        // 1) Carve the panel so it sits above your dialogue box:
        panelRT.anchorMin = new Vector2(0f, 0f);
        panelRT.anchorMax = new Vector2(1f, 1f);
        panelRT.offsetMin = new Vector2(0f, dialogueHeight);
        panelRT.offsetMax = new Vector2(0f, 0f);

        // 2) Sanity‐check your TMP reference
        if (historyText == null)
        {
            Debug.LogError("HistoryFeed: historyText not assigned!");
            enabled = false;
            return;
        }

        // 3) Ensure TMP top‐left & wrapping
        historyText.alignment          = TextAlignmentOptions.TopLeft;
        historyText.enableWordWrapping = true;
        historyText.overflowMode       = TextOverflowModes.Overflow;

        // 4) Fix width to 1800px and left inset to sideMargin
        var txtRT = historyText.rectTransform;
        txtRT.anchorMin        = new Vector2(0f, 1f);
        txtRT.anchorMax        = new Vector2(0f, 1f);
        txtRT.pivot            = new Vector2(0f, 1f);
        txtRT.anchoredPosition = new Vector2(sideMargin, 0f);
        txtRT.sizeDelta        = new Vector2(1800f, txtRT.sizeDelta.y);

        // 5) Grab the ScrollRect so we can drive it
        scrollRect = GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
            scrollRect.scrollSensitivity = wheelScrollSensitivity;

        // 6) Load & display
        RefreshAllTime();
    }
    void Update()
    {
        if (scrollRect == null) return;

        // Mouse wheel
        float wheel = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(wheel) > 0.001f)
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition + wheel * wheelScrollSensitivity
            );
        }

        // Arrow keys
        if (Input.GetKey(KeyCode.UpArrow))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition + arrowScrollSpeed * Time.unscaledDeltaTime
            );
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition - arrowScrollSpeed * Time.unscaledDeltaTime
            );
        }
    }
    /// <summary>
    /// Fetch all‐time history (every session for this user),
    /// filtered to the current NPC if one is set.
    /// </summary>
    public void RefreshAllTime()
    {
        StartCoroutine(FetchAndPopulate("allTime"));
    }

    IEnumerator FetchAndPopulate(string scope)
    {
        // *** LOADING ANIMATION: begin ***
        if (loadingAnimation != null) StopCoroutine(loadingAnimation);
        loadingAnimation = StartCoroutine(LoadingDots());
        // 1) Build base URL
        string sid = SessionManager.Instance?.SessionId;
        if (string.IsNullOrEmpty(sid))
        {
            // stop animation if we bail
            if (loadingAnimation != null) StopCoroutine(loadingAnimation);
            yield break;
        }

        var urlBuilder = new StringBuilder();
        urlBuilder.Append(ConfigSO.Instance.historyApiUrl).Append("/history")
                  .Append("?sessionId=").Append(UnityWebRequest.EscapeURL(sid))
                  .Append("&scope=").Append(UnityWebRequest.EscapeURL(scope));

        // 2) Append npcId if any
        var dm = FindObjectOfType<DialogueManager>();
        if (dm != null && !string.IsNullOrEmpty(dm.currentNpcId))
        {
            urlBuilder.Append("&npcId=")
                      .Append(UnityWebRequest.EscapeURL(dm.currentNpcId));
        }

        string url = urlBuilder.ToString();

        // 3) Send request
        using var req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();
        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"History fetch failed: {req.error}");
            if (loadingAnimation != null) StopCoroutine(loadingAnimation);
            historyText.text = $"Error: {req.error}";
            yield break;
        }

        // 4) Parse into your existing ChatModel.cs types
        var hr = JsonUtility.FromJson<HistoryResponse>(req.downloadHandler.text);

        // 5) Flatten & cap
        var allMsgs = new List<ChatMessage>();
        foreach (var sess in hr.sessions)
            allMsgs.AddRange(sess.messages);

        if (allMsgs.Count > maxMessages)
            allMsgs = allMsgs.GetRange(allMsgs.Count - maxMessages, maxMessages);

        // 6) Build one big text blob
        var sb = new StringBuilder();
        foreach (var msg in allMsgs)
        {
            bool isPlayer = msg.speaker.Equals("player", System.StringComparison.OrdinalIgnoreCase);
            string colHex = isPlayer ? "FF0000" : "0000FF";
            sb.AppendLine($"<color=#{colHex}>{msg.speaker}:</color> {msg.text}");
        }
        historyText.text = sb.ToString();
         
         // *** LOADING ANIMATION: end ***
        if (loadingAnimation != null) StopCoroutine(loadingAnimation);
        historyText.text = sb.ToString();

        // 7) Scroll to top
        Canvas.ForceUpdateCanvases();
        var scroll = GetComponentInParent<ScrollRect>();
        if (scroll != null)
            scroll.verticalNormalizedPosition = 0f;
    }
    /// <summary>
    /// “Loading.” → “Loading..” → “Loading...” loop
    /// </summary>
    IEnumerator LoadingDots()
    {
        const string baseText = "Loading";
        int dotCount = 0;
        while (true)
        {
            historyText.text = baseText + new string('.', dotCount + 1);
            dotCount = (dotCount + 1) % 3;
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }
}
