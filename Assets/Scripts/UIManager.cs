using UnityEngine;
using TMPro;  // ← for TMP_InputField & TMP_Text

public class UIManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject        loginPanel;
    public GameObject        registerPanel;
    public TMP_InputField    enterPasswordField;    // drag in your “Enter Password” field
    public TMP_InputField    confirmPasswordField;  // drag in your “Confirm Password” field

    void Awake()
    {
        // configure both fields as password inputs, and reset their placeholders
        SetupPasswordField(enterPasswordField,   "Enter Password");
        SetupPasswordField(confirmPasswordField, "Confirm Password");
    }

    void SetupPasswordField(TMP_InputField field, string placeholderText)
    {
        if (field == null) return;

        // 1) Mask input as password
        field.contentType = TMP_InputField.ContentType.Password;

        // 2) Clear any prefilled text so placeholder is visible
        field.text = "";

        // 3) Ensure the placeholder shows your friendly prompt
        if (field.placeholder is TMP_Text ph)
            ph.text = placeholderText;

        // 4) Force TMP to refresh visuals immediately
        field.ForceLabelUpdate();
    }

    /// <summary>
    /// Show the Login panel, hide the Register panel.
    /// </summary>
    public void ShowLogin()
    {
        if (loginPanel != null)    loginPanel.SetActive(true);
        if (registerPanel != null) registerPanel.SetActive(false);
    }

    /// <summary>
    /// Show the Register panel, hide the Login panel.
    /// </summary>
    public void ShowRegister()
    {
        if (loginPanel != null)    loginPanel.SetActive(false);
        if (registerPanel != null) registerPanel.SetActive(true);
    }
}
