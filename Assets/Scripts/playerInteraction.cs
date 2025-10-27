using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class PlayerInteraction : MonoBehaviour
{
    private NPCDialogue currentNPCDialogue;

    void Update()
    {
        // Ignore Space while typing in any TMP InputField
        if (IsInputFieldFocused()) return;

        if (currentNPCDialogue != null && Input.GetKeyDown(KeyCode.Space))
            currentNPCDialogue.TriggerDialogue(transform.position);
    }

    bool IsInputFieldFocused()
    {
        if (EventSystem.current == null) return false;
        GameObject go = EventSystem.current.currentSelectedGameObject;
        if (go == null) return false;
        return go.GetComponentInParent<TMP_InputField>() != null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("NPC"))
            currentNPCDialogue = other.GetComponent<NPCDialogue>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("NPC") && currentNPCDialogue != null)
        {
            currentNPCDialogue.EndDialogue();
            currentNPCDialogue = null;
        }
    }
}
