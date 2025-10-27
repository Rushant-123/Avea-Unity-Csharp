using UnityEngine;

/// <summary>
/// Handles exclamation, facing-the-player, camera snap and kicking-off / ending a
/// DialogueManager conversation for a single NPC.
/// </summary>
[RequireComponent(typeof(Animator))]
public class NPCDialogue : MonoBehaviour
{
    // ────────────────────────── Inspector Fields ──────────────────────────
    [Header("Exclamation & Dialogue")]
    public GameObject exclamationPrefab;          // prefab shown above the NPC
    public Vector2    dialogueOffset = new Vector2(0, 2); // offset for the prefab

    [Header("Dialogue Setup")]
    [Tooltip("Display-name for this NPC")] 
    public string npcName = "NPC";
    [Tooltip("Line spoken the first time")] 
    public string starterDialogue = "Hello there!";

    [Header("Dialogue UI (assign)")]
    public GameObject dialoguePanel;   // panel that holds DialogueManager

    [Header("Player Controller (assign)")]
    public GridPlayerController playerController;

    [Header("Interaction Cool-down")]
    public float interactionCooldown = 1f;
    float      lastInteractionTime   = -999f;

    // ───────────────────────────── Unity Flow ─────────────────────────────
    void Start() => dialoguePanel?.SetActive(false);

    void Update()
    {
        // ESC closes the panel
        if (dialoguePanel != null &&
            dialoguePanel.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            EndDialogue();
        }
    }

    // ───────────────────────────── Public API ─────────────────────────────
    /// <summary>Called by PlayerInteraction when the player
    /// presses Space while in range.</summary>
    public void TriggerDialogue(Vector3 playerPosition)
    {
        // 1) simple cool-down so you can’t spam the key
        if (Time.time - lastInteractionTime < interactionCooldown) return;
        lastInteractionTime = Time.time;

        // 2) Face the player (snap to cardinal)
        FacePoint(playerPosition);

        // 3) Pop the exclamation
        if (exclamationPrefab != null)
        {
            Instantiate(
                exclamationPrefab,
                transform.position + (Vector3)dialogueOffset,
                Quaternion.identity
            );
        }

        // 4) Show the dialogue panel & begin conversation
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);

            // Camera: center both characters above the panel
            var cam = Object.FindFirstObjectByType<PokemonCameraController>();
            if (cam != null && playerController != null)
                cam.StartConversation(playerController.transform, transform);

            // Dialogue lines
            var dm = dialoguePanel.GetComponent<DialogueManager>();
            if (dm != null)
            {
                // ←── **New**: inject session & NPC IDs dynamically
                dm.currentSessionId = SessionManager.Instance.SessionId;
                dm.currentNpcId     = npcName;

                dm.StartNPCDialogue(npcName, starterDialogue);
            }
        }

        // 5) Freeze player
        playerController?.LockMovement();
    }

    /// <summary>Closes the panel and restores normal control.</summary>
    public void EndDialogue()
    {
        dialoguePanel?.SetActive(false);
        var cam = Object.FindFirstObjectByType<PokemonCameraController>();
        cam?.EndConversation();
        playerController?.UnlockMovement();
    }

    // ──────────────────────────── Helpers ────────────────────────────────
    void FacePoint(Vector3 worldPos)
    {
        Vector2 raw = worldPos - transform.position;
        Vector2 dir = Mathf.Abs(raw.x) > Mathf.Abs(raw.y)
            ? new Vector2(Mathf.Sign(raw.x), 0)
            : new Vector2(0, Mathf.Sign(raw.y));

        var anim = GetComponent<Animator>();
        anim.SetFloat("MoveX", dir.x);
        anim.SetFloat("MoveY", dir.y);
    }
}
