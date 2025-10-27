using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public Text npcText;          // assign a UI Text for NPC lines
    public Text playerText;       // assign a UI Text for player lines
    public InputField inputField; // your ChatInputField

    public void ShowNPCLine(string line)
    {
        npcText.text = line;
    }

    public void ShowPlayerLine(string line)
    {
        playerText.text = line;
    }

    public void FocusInputField()
    {
        inputField.ActivateInputField();
    }
}
