using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PokemonCameraController : MonoBehaviour
{
    [Header("Follow Target")]
    public Transform target;                // Your player’s transform when not in conversation
    public float smoothTime = 0.15f;        // seconds to catch up

    [Header("Orthographic Zoom")]
    public float orthoSize = 4.5f;

    [Header("Level Bounds (world units)")]
    public Vector2 minBounds;
    public Vector2 maxBounds;

    [Header("UI Overlay References")]
    [Tooltip("The RectTransform of your dialogue/UI panel")]
    public RectTransform dialoguePanelRect;
    [Tooltip("The RectTransform of your Canvas")]
    public RectTransform canvasRect;

    // Conversation override
    bool inConversation = false;
    Transform convA, convB;

    Camera cam;
    Vector3 velocity;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
    }

    void LateUpdate()
    {
        // Determine base world offset for UI panel
        float worldHeight = 2f * cam.orthographicSize;
        float panelLocalH = (dialoguePanelRect != null) ? dialoguePanelRect.rect.height : 0f;
        float canvasLocalH = (canvasRect != null) ? canvasRect.rect.height : 1f;
        float panelWU = (panelLocalH / canvasLocalH) * worldHeight;

        // Choose source position: conversation midpoint or single target
        Vector3 rawPos;
        if (inConversation && convA != null && convB != null)
        {
            // midpoint of participants, shifted by half panelWU
            Vector3 mid = (convA.position + convB.position) * 0.5f;
            rawPos = new Vector3(
                mid.x,
                mid.y - (panelWU * 0.5f),
                transform.position.z
            );
        }
        else if (target != null)
        {
            // single target, shift down by full panelWU so they sit just above
            rawPos = new Vector3(
                target.position.x,
                target.position.y - panelWU,
                transform.position.z
            );
        }
        else
        {
            return;
        }

        // Clamp into level bounds
        Vector3 clamped = ClampToBounds(rawPos);

        // Smoothly move toward it
        transform.position = Vector3.SmoothDamp(
            transform.position,
            clamped,
            ref velocity,
            smoothTime
        );
    }

    /// <summary>
    /// Starts a conversation mode, causing the camera to center on the midpoint of a & b.
    /// </summary>
    public void StartConversation(Transform a, Transform b)
    {
        convA = a;
        convB = b;
        inConversation = true;
        velocity = Vector3.zero; // reset smoothing
        // initial snap
        LateUpdate();
    }

    /// <summary>
    /// Ends conversation mode, switching back to follow 'target'.
    /// </summary>
    public void EndConversation()
    {
        inConversation = false;
        velocity = Vector3.zero;
    }

    /// <summary>
    /// Helper to clamp a world position into camera bounds.
    /// </summary>
    private Vector3 ClampToBounds(Vector3 rawPos)
    {
        float halfH = cam.orthographicSize;
        float halfW = cam.aspect * halfH;
        float x = Mathf.Clamp(rawPos.x, minBounds.x + halfW, maxBounds.x - halfW);
        float y = Mathf.Clamp(rawPos.y, minBounds.y + halfH, maxBounds.y - halfH);
        return new Vector3(x, y, rawPos.z);
    }

    void OnDrawGizmosSelected()
    {
        if (cam == null) cam = GetComponent<Camera>();
        float halfH = cam.orthographicSize;
        float halfW = cam.aspect * halfH;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(minBounds.x, minBounds.y, 0), new Vector3(maxBounds.x, minBounds.y, 0));
        Gizmos.DrawLine(new Vector3(maxBounds.x, minBounds.y, 0), new Vector3(maxBounds.x, maxBounds.y, 0));
        Gizmos.DrawLine(new Vector3(maxBounds.x, maxBounds.y, 0), new Vector3(minBounds.x, maxBounds.y, 0));
        Gizmos.DrawLine(new Vector3(minBounds.x, maxBounds.y, 0), new Vector3(minBounds.x, minBounds.y, 0));

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(halfW * 2, halfH * 2, 0));
    }
}
