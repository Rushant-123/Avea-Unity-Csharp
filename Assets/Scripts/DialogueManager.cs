using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using TMPro;  // ← for TextOverflowModes

[RequireComponent(typeof(RectTransform))]
public class DialogueManager : MonoBehaviour
{
    /* ---------------- Inspector ---------------- */
    [Header("NPC UI")]
    [SerializeField] TextMeshProUGUI npcText             = null;
    [SerializeField] TextMeshProUGUI MoreArrowDown       = null;   // ▼
    [SerializeField] TextMeshProUGUI MoreArrowUp         = null;   // ▲

    [Header("Player UI")]
    [SerializeField] GameObject       inputContainer     = null;   // parent of label + input
    [SerializeField] TextMeshProUGUI  playerLabel        = null;   // “Player :”
    [SerializeField] TMP_InputField   playerInput        = null;   // multiline input

    [Header("History Toggle")]
    [SerializeField] GameObject       historyToggleButton= null;    // button that slides the HistoryPanel

    [Header("Typing Indicator")]
    [SerializeField] TextMeshProUGUI  typingIndicator    = null;    // “GymBro Dan: . .. ...” indicator

    [Header("Dialogue Settings")]
    public int   maxCharsPerLine = 40;
    public bool  useAutoSizing   = false;
    public float fontSizeMin     = 36f;
    public float fontSizeMax     = 72f;
    public float fixedFontSize   = 60f;
    public Color bodyColor       = Color.black;
    public string fontResourcePath;

    [Header("Arrow")]
    public float arrowFontSize = 60f;
    public float arrowInsetX   = 30f;
    public float arrowInsetY   = 10f;

    [Header("Dialogue Limits")]
    [Tooltip("Max characters per page when showing AI replies")]
    public int maxCharsPerPage = 120; // unused now, line-based

    [Header("API Integration")]
    [Tooltip("Drag in your NPCApiClient GameObject here")]
    public NPCApiClient       apiClient         = null;
    [Tooltip("Drag in your ChatHistoryManager GameObject here")]
    public ChatHistoryManager historyManager    = null;

    [HideInInspector] public string currentSessionId = "";
    [HideInInspector] public string currentNpcId     = "";

    /* ---------------- runtime ---------------- */
    readonly Queue<string> lineQ               = new();
    readonly Stack<string> backQ               = new();
    bool   isPlayerTurn                        = false;
    string _npcResponseBuffer                  = "";
    Coroutine typingCoroutine                  = null;

    /* ---------------- Awake ---------------- */
    void Awake()
    {
        // hide everything initially
        inputContainer         ?.SetActive(false);
        MoreArrowDown         ?.gameObject.SetActive(false);
        MoreArrowUp           ?.gameObject.SetActive(false);
        historyToggleButton   ?.SetActive(false);

        // configure & hide typingIndicator, then stretch it
        if (typingIndicator != null)
        {
            typingIndicator.gameObject.SetActive(false);
            var tiRT = typingIndicator.rectTransform;
            tiRT.anchorMin = new Vector2(0f, 0f);
            tiRT.anchorMax = new Vector2(1f, 1f);
            tiRT.offsetMin = new Vector2(120f, 20f);
            tiRT.offsetMax = new Vector2(-80f, -20f);
        }

        // load font
        TMP_FontAsset fontAsset = string.IsNullOrEmpty(fontResourcePath)
            ? null
            : Resources.Load<TMP_FontAsset>(fontResourcePath);

        // initialize text elements
        InitText(npcText,        fontAsset);
        InitText(playerLabel,    fontAsset);
        InitText(playerInput?.textComponent, fontAsset);
        if (playerInput?.placeholder is TMP_Text ph)
            InitText(ph, fontAsset, fixedFontSize, 0.4f);
        InitText(MoreArrowDown,   fontAsset, arrowFontSize);
        InitText(MoreArrowUp,     fontAsset, arrowFontSize);
        InitText(typingIndicator, fontAsset, fixedFontSize);

        if (playerInput)
        {
            playerInput.caretColor        = bodyColor;
            playerInput.lineType          = TMP_InputField.LineType.MultiLineSubmit;
            playerInput.scrollSensitivity = 1;
            if (playerInput.textComponent != null)
                playerInput.textComponent.overflowMode = TextOverflowModes.Overflow;
            if (playerInput.TryGetComponent(out Image bg))
                bg.color = Color.clear;
        }

        PlaceArrow(MoreArrowDown, bottom: true);
        PlaceArrow(MoreArrowUp,   bottom: false);

        ConfigureLayout();
        UpdateArrows();
    }

    /* ---------- Layout helper ---------- */
    void ConfigureLayout()
    {
        if (!inputContainer || !playerLabel || !playerInput) return;
        var h = inputContainer.GetComponent<HorizontalLayoutGroup>()
                 ?? inputContainer.AddComponent<HorizontalLayoutGroup>();
        h.padding                = new RectOffset(20, 20, 5, 5);
        h.spacing                = 10;
        h.childAlignment         = TextAnchor.UpperLeft;
        h.childForceExpandHeight = false;
        h.childForceExpandWidth  = true;
        h.childControlHeight     = true;

        const float rowHeight = 240f;
        var el = playerLabel.GetComponent<LayoutElement>()
                  ?? playerLabel.gameObject.AddComponent<LayoutElement>();
        el.preferredWidth  = 230;
        el.preferredHeight = rowHeight;
        el.minHeight       = rowHeight;

        var ei = playerInput.GetComponent<LayoutElement>()
                  ?? playerInput.gameObject.AddComponent<LayoutElement>();
        ei.preferredHeight = rowHeight;
        ei.minHeight       = rowHeight;
        ei.flexibleWidth   = 1;
    }

    /* ---------------- Update / paging / player turn ---------------- */
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
       {

        // // also immediately collapse/hide any open history panel
        //    var histToggle = FindObjectOfType<HistoryPanelToggle>();
        //    histToggle?.CollapseInstant();
         // close the dialogue
           FindFirstObjectByType<NPCDialogue>()?.EndDialogue();

       }
            


        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (isPlayerTurn)
            {
                if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
                    SubmitPlayerLine();
            }
            else
            {
                if (lineQ.Count > 0) ShowNextLine();
                else                 StartPlayerTurn();
            }
            return;
        }

        if (!isPlayerTurn && Input.GetKeyDown(KeyCode.Tab) && backQ.Count > 0)
            ShowPreviousLine();
    }

        void OnDisable()
    {
        // Whenever the DialogueManager is disabled (dialogue closed),
        // also hide the history-toggle button so it can't linger on screen.
        historyToggleButton?.SetActive(false);
        var histToggle = FindObjectOfType<HistoryPanelToggle>();
        if (histToggle != null)
            histToggle.CollapseInstant();
    }

    /* ---------------- Public API ---------------- */
    public void StartNPCDialogue(string npcName, string dialogue)
    {
        lineQ.Clear(); backQ.Clear(); isPlayerTurn = false;
        inputContainer?.SetActive(false);
        npcText.text = "";
        MoreArrowDown?.SetText("");
        MoreArrowUp?.SetText("");
        historyToggleButton?.SetActive(true);

        historyManager?.AddEntry(npcName, dialogue);

        string full = $"<color=blue><b>{npcName}:</b></color> "
                    + $"<color=#{ColorUtility.ToHtmlStringRGBA(bodyColor)}>{dialogue}</color>";

        SplitIntoPages(full);
        ShowNextLine();
    }

    void ShowNextLine()
    {
        if (!string.IsNullOrEmpty(npcText.text))
            backQ.Push(npcText.text);
        npcText.text = FormatLine(lineQ.Dequeue());
        UpdateArrows();
    }

    void ShowPreviousLine()
    {
        if (backQ.Count == 0) return;
        string prev = backQ.Pop();
        lineQ.EnqueueFront(npcText.text);
        npcText.text = prev;
        UpdateArrows();
    }

    void UpdateArrows()
    {
        if (MoreArrowDown != null)
        {
            bool hasNext = lineQ.Count > 0;
            MoreArrowDown.gameObject.SetActive(hasNext);
            MoreArrowDown.SetText(hasNext ? "▼" : "");
        }
        if (MoreArrowUp != null)
        {
            bool hasPrev = backQ.Count > 0;
            MoreArrowUp.gameObject.SetActive(hasPrev);
            MoreArrowUp.SetText(hasPrev ? "▲" : "");
        }
    }

    /* ---------- player turn ---------- */
    void StartPlayerTurn()
    {
        isPlayerTurn = true;
        npcText.text = "";
        UpdateArrows();
        inputContainer?.SetActive(true);
        historyToggleButton?.SetActive(true);

        playerLabel.SetText("<color=red><b>Player</b></color>:");
        playerInput.text = "";
        playerInput.ActivateInputField();
    }

    // ←–––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––
    // UPDATED: only this method changed to send the right “t”
    // ←–––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––––
    void SubmitPlayerLine()
    {
        Debug.Log("SubmitPlayerLine() called! isPlayerTurn=" + isPlayerTurn);

        // 1️⃣ Grab and trim the player's message
        string t = playerInput.text.Trim();
        if (t.Length == 0) return;

        // 2️⃣ Clear NPC text so only dots show
        npcText.text = "";

        // 3️⃣ Hide the player input UI
        inputContainer?.SetActive(false);
        isPlayerTurn = false;

        // 4️⃣ Add to history
        historyManager?.AddEntry("player", t);

        // 5️⃣ Kick off typing animation
        if (typingIndicator != null)
        {
            typingIndicator.gameObject.SetActive(true);
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeDots());
        }

        // 6️⃣ Send **t** (playerInput) to the API
        _npcResponseBuffer = "";
        if (apiClient != null &&
            !string.IsNullOrEmpty(currentSessionId) &&
            !string.IsNullOrEmpty(currentNpcId))
        {
            playerInput.interactable = false;
            StartCoroutine(apiClient.StreamNpcTurn(
                currentSessionId,
                currentNpcId,
                t,      // ← correct: send the player's text
                delta => _npcResponseBuffer += delta,
                ()    => { playerInput.interactable = true; ProcessFullNpcReply(); },
                err   => { Debug.LogError("NPC API error: " + err); playerInput.interactable = true; }
            ));
        }
    }

    void ProcessFullNpcReply()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        if (typingIndicator != null)
            typingIndicator.gameObject.SetActive(false);

        historyManager?.AddEntry(currentNpcId, _npcResponseBuffer);

        string full = $"<color=blue><b>{currentNpcId}:</b></color> {_npcResponseBuffer}";
        SplitIntoPages(full);
        ShowNextLine();

        _npcResponseBuffer = "";

        var historyFeed = FindObjectOfType<HistoryFeed>();
        if (historyFeed != null)
            historyFeed.RefreshAllTime();
    }

    IEnumerator TypeDots()
    {
        var dots = new[] { ".", "..", "..." };
        int idx = 0;
        while (true)
        {
            typingIndicator.text = $"<color=blue><b>{currentNpcId}:</b></color> {dots[idx]}";
            idx = (idx + 1) % dots.Length;
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    void SplitIntoPages(string t)
    {
        lineQ.Clear(); backQ.Clear();
        string cur = "";
        foreach (var w in t.Split(' '))
        {
            string candidate = string.IsNullOrEmpty(cur) ? w : $"{cur} {w}";
            string visible   = Regex.Replace(candidate, "<.*?>", "");
            if (visible.Length > maxCharsPerLine)
            {
                lineQ.Enqueue(cur.Trim());
                cur = w;
            }
            else cur = candidate;
        }
        if (!string.IsNullOrEmpty(cur))
            lineQ.Enqueue(cur.Trim());
    }

    void InitText(TMP_Text txt, TMP_FontAsset font, float size = -1, float alpha = 1f)
    {
        if (txt == null) return;
        if (font != null) txt.font = font;
        txt.color              = new Color(bodyColor.r, bodyColor.g, bodyColor.b, alpha);
        txt.enableWordWrapping = true;
        txt.alignment          = TextAlignmentOptions.TopLeft;
        txt.overflowMode       = TextOverflowModes.Truncate;
        if (size >= 0)           txt.fontSize = size;
        else if (!useAutoSizing) txt.fontSize = fixedFontSize;
        else
        {
            txt.enableAutoSizing = true;
            txt.fontSizeMin      = fontSizeMin;
            txt.fontSizeMax      = fontSizeMax;
        }
    }

    void PlaceArrow(TextMeshProUGUI arrow, bool bottom)
    {
        if (arrow == null) return;
        var rt = arrow.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(1, bottom ? 0 : 1);
        rt.pivot     = new Vector2(1, bottom ? 0 : 1);
        rt.anchoredPosition = new Vector2(-arrowInsetX,
                                         bottom ? arrowInsetY : -arrowInsetY);
        rt.sizeDelta        = new Vector2(arrowFontSize, arrowFontSize);
    }

    string FormatLine(string l) =>
        l.StartsWith("<color=blue>") ? l
        : $"<color=#{ColorUtility.ToHtmlStringRGBA(bodyColor)}>{l}</color>";
}

// small extension to let you push back onto a Queue
static class QueueExt
{
    public static void EnqueueFront<T>(this Queue<T> q, T item)
    {
        var arr = q.ToArray(); q.Clear(); q.Enqueue(item);
        foreach (var e in arr) q.Enqueue(e);
    }
}
