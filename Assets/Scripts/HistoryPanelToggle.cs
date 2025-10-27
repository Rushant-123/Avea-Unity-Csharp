using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Slides the HistoryPanel between a small strip (collapsed) and a full-screen overlay (expanded),
/// and enables/disables the panel’s GameObject so it doesn’t intercept clicks while hidden.
/// Attach to the HistoryToggleButton and wire Button.onClick → Toggle().
/// </summary>
[RequireComponent(typeof(Button))]
public class HistoryPanelToggle : MonoBehaviour
{
    [Header("Panel & Animation")]
    [SerializeField] RectTransform historyPanel;   // panel we slide
    [SerializeField] float dialogueHeight  = 270f; // matches DialoguePanel height
    [SerializeField] float animTime        = 0.25f;
    [SerializeField] AnimationCurve ease   = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Optional icon swap")]
    [SerializeField] Image  arrowImage;
    [SerializeField] Sprite arrowUpSprite;   // panel is hidden
    [SerializeField] Sprite arrowDownSprite; // panel is shown

    bool      expanded = false;
    Coroutine slideCo  = null;

    /* ---------- life-cycle ---------- */
    void Awake()
    {
        CollapseInstant();  // start hidden
        GetComponent<Button>().onClick.AddListener(Toggle);

        if (arrowImage && arrowUpSprite)
            arrowImage.sprite = arrowUpSprite;
    }

    void Update()
    {
        // Alt toggles the history panel
        if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
            Toggle();

        // Escape always collapses if it’s currently expanded
        if (Input.GetKeyDown(KeyCode.Escape) && expanded)
            Toggle();
    }

    /// <summary>
    /// If this toggle button ever gets disabled (eg: dialogue closed),
    /// immediately collapse & hide the history panel.
    /// </summary>
    void OnDisable()
    {
        CollapseInstant();
    }

    /* ---------- public ---------- */
    public void Toggle()
    {
        expanded = !expanded;

        if (slideCo != null) StopCoroutine(slideCo);
        slideCo = StartCoroutine(Slide(expanded));

        // swap icon
        if (arrowImage && arrowUpSprite && arrowDownSprite)
            arrowImage.sprite = expanded ? arrowDownSprite : arrowUpSprite;
    }

    /// <summary>
    /// Snap to fully‐collapsed instantly (no animation).
    /// </summary>
    public void CollapseInstant()
    {
        historyPanel.anchorMin   = new Vector2(0, 0);
        historyPanel.anchorMax   = new Vector2(1, 0);
        historyPanel.offsetMin   = Vector2.zero;
        historyPanel.offsetMax   = new Vector2(0, dialogueHeight);
        historyPanel.gameObject.SetActive(false);
        expanded = false;

        // restore “collapsed” icon
        if (arrowImage && arrowUpSprite)
            arrowImage.sprite = arrowUpSprite;

        // kill any in-flight slide
        if (slideCo != null)
        {
            StopCoroutine(slideCo);
            slideCo = null;
        }
    }

    /* ---------- animation ---------- */
    IEnumerator Slide(bool toExpanded)
    {
        // if expanding, make it active first
        if (toExpanded && !historyPanel.gameObject.activeSelf)
            historyPanel.gameObject.SetActive(true);

        float startY   = historyPanel.anchorMax.y;   // 0 = collapsed, 1 = expanded
        float startOff = historyPanel.offsetMax.y;   // dialogueHeight → 0
        float endY     = toExpanded ? 1f : 0f;
        float endOff   = toExpanded ? 0f : dialogueHeight;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / animTime;
            float k = ease.Evaluate(Mathf.Clamp01(t));

            historyPanel.anchorMax = new Vector2(1, Mathf.Lerp(startY, endY, k));
            historyPanel.offsetMax = new Vector2(0, Mathf.Lerp(startOff, endOff, k));
            yield return null;
        }

        // final snap
        historyPanel.anchorMax = new Vector2(1, endY);
        historyPanel.offsetMax = new Vector2(0, endOff);

        if (!toExpanded)
            historyPanel.gameObject.SetActive(false);

        slideCo = null;
    }
}
