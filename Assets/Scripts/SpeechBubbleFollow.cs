using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SpeechBubbleFollow : MonoBehaviour {
    [Tooltip("The world‑space Transform this bubble should hover above")]
    public Transform target;

    [Tooltip("Extra gap (in world‑units) above the sprite’s top")]
    public float extraOffset = 0.2f;

    [HideInInspector] public bool isTalking = false;

    RectTransform bubbleRect;
    RectTransform canvasRect;
    Camera        uiCamera;

    void Awake() {
        bubbleRect = GetComponent<RectTransform>();
        var canvas = GetComponentInParent<Canvas>();
        canvasRect = canvas.GetComponent<RectTransform>();
        uiCamera   = (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                     ? null 
                     : canvas.worldCamera;
    }

    void LateUpdate() {
        if (!isTalking || target == null) return;

        // 1) Find world point above the sprite
        float spriteHeight = 0f;
        var sr = target.GetComponent<SpriteRenderer>();
        if (sr != null) spriteHeight = sr.bounds.size.y;
        float vertOffset = (spriteHeight * 0.5f) + extraOffset;
        Vector3 worldPt  = target.position + Vector3.up * vertOffset;

        // 2) Convert world→screen, then screen→canvas local
        Vector3 screenPt = Camera.main.WorldToScreenPoint(worldPt);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPt,
            uiCamera,
            out Vector2 localPt
        );

        // 3) Clamp in canvas local space
        Rect  bounds   = canvasRect.rect;
        Vector2 half   = bubbleRect.rect.size * 0.5f;
        localPt.x = Mathf.Clamp(localPt.x, bounds.xMin + half.x, bounds.xMax - half.x);
        localPt.y = Mathf.Clamp(localPt.y, bounds.yMin + half.y, bounds.yMax - half.y);

        // 4) Apply
        bubbleRect.anchoredPosition = localPt;
    }
}
