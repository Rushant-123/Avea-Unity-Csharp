using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;  // ← for scene loading
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class RegisterRequest
{
    public string username;
    public string password;
    public string email;    // if you're collecting email
}

[System.Serializable]
public class LoginRequest
{
    public string username;
    public string password;
}

// ← to parse your server’s JSON response
[System.Serializable]
public class AuthResponse
{
    public string sessionId;
}

public class AuthManager : MonoBehaviour
{
    [Header("––––– Register Fields –––––")]
    public TMP_InputField registerUsername;
    public TMP_InputField registerEmail;             
    public TMP_InputField registerPassword;
    public TMP_InputField registerConfirmPassword;
    public Button         registerButton;

    [Header("––––– Login Fields –––––")]
    public TMP_InputField loginUsername;
    public TMP_InputField loginPassword;
    public Button         loginButton;

    [Header("Feedback")]
    [Tooltip("Single feedback text, shown at the top for both Register & Login")]
    public TMP_Text       feedbackText;

    [Header("Audio")]
    [Tooltip("Looping BGM on this screen")]
    public AudioSource bgmSource;
    public AudioClip   bgmLoop;
    [Tooltip("One-shot SFX when login/register starts")]
    public AudioSource sfxSource;
    public AudioClip   submitClip;

    void Start()
    {
        // 1) Button hooks
        registerButton.onClick.AddListener(Register);
        loginButton  .onClick.AddListener(Login);

        // 2) Use MultiLineSubmit so Enter fires onSubmit
        registerUsername.lineType        = TMP_InputField.LineType.SingleLine;
        registerPassword.lineType        = TMP_InputField.LineType.MultiLineSubmit;
        registerConfirmPassword.lineType = TMP_InputField.LineType.MultiLineSubmit;
        loginUsername.lineType           = TMP_InputField.LineType.SingleLine;
        loginPassword.lineType           = TMP_InputField.LineType.MultiLineSubmit;

        // 3) onSubmit hooks
        registerPassword.onSubmit.AddListener(_ => Register());
        registerConfirmPassword.onSubmit.AddListener(_ => Register());
        loginPassword.onSubmit.AddListener(_ => Login());

        // 4) Swallow Tabs on all fields and advance focus
        registerUsername.onValidateInput        += ValidateNoTab;
        registerPassword.onValidateInput        += ValidateNoTab;
        registerConfirmPassword.onValidateInput += ValidateNoTab;
        loginUsername.onValidateInput           += ValidateNoTab;
        loginPassword.onValidateInput           += ValidateNoTab;

        // 5) clear any old feedback
        if (feedbackText != null)
            feedbackText.text = "";

        // 6) start looping BGM
        if (bgmSource != null && bgmLoop != null)
        {
            bgmSource.clip = bgmLoop;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // if user types a tab, advance focus and swallow the character
    char ValidateNoTab(string text, int charIndex, char addedChar)
    {
        if (addedChar == '\t')
        {
            AdvanceFocus();
            return '\0';
        }
        return addedChar;
    }

    // define your desired tab order here
    void AdvanceFocus()
    {
        if (registerUsername.isFocused)
            registerPassword.ActivateInputField();
        else if (registerPassword.isFocused)
            registerConfirmPassword.ActivateInputField();
        else if (registerConfirmPassword.isFocused)
            loginUsername.ActivateInputField();
        else if (loginUsername.isFocused)
            loginPassword.ActivateInputField();
        else if (loginPassword.isFocused)
            registerUsername.ActivateInputField();
    }

    public void Register()
    {
        // stop BGM and play submit SFX
        bgmSource?.Stop();
        if (sfxSource != null && submitClip != null)
            sfxSource.PlayOneShot(submitClip);

        // clear feedback each time
        feedbackText.text = "";

        if (registerPassword.text != registerConfirmPassword.text)
        {
            feedbackText.text = "Passwords don’t match!";
            return;
        }

        StartCoroutine(DoRegister(
            registerUsername.text,
            registerPassword.text,
            registerEmail != null ? registerEmail.text : ""
        ));
    }

    IEnumerator DoRegister(string user, string pass, string email)
    {
        if (feedbackText != null)
            feedbackText.text = "Registering…";

        var payload = new RegisterRequest {
            username = user,
            password = pass,
            email    = email
        };
        string json = JsonUtility.ToJson(payload);

        using var uwr = new UnityWebRequest($"{ConfigSO.Instance.authApiUrl}/auth/register", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        uwr.uploadHandler   = new UploadHandlerRaw(bodyRaw);
        uwr.downloadHandler = new DownloadHandlerBuffer();
        uwr.SetRequestHeader("Content-Type", "application/json");

        yield return uwr.SendWebRequest();

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            feedbackText.text = "Error: " + uwr.error;
            Debug.LogError($"[Auth] Register failed: {uwr.error}");
        }
        else
        {
            feedbackText.text = "Success! Logging you in…";
            Debug.Log($"[Auth] Register succeeded: {uwr.downloadHandler.text}");

            var resp = JsonUtility.FromJson<AuthResponse>(uwr.downloadHandler.text);
            SessionManager.Instance.SetSession(resp.sessionId);
            SceneManager.LoadScene(ConfigSO.Instance.defaultGameSceneName);
        }
    }

    public void Login()
    {
        // stop BGM and play submit SFX
        bgmSource?.Stop();
        if (sfxSource != null && submitClip != null)
            sfxSource.PlayOneShot(submitClip);

        // clear feedback each time
        feedbackText.text = "";
        StartCoroutine(DoLogin(
            loginUsername.text,
            loginPassword.text
        ));
    }

    IEnumerator DoLogin(string user, string pass)
    {
        if (feedbackText != null)
            feedbackText.text = "Logging in…";

        var payload = new LoginRequest {
            username = user,
            password = pass
        };
        string json = JsonUtility.ToJson(payload);

        using var uwr = new UnityWebRequest($"{ConfigSO.Instance.authApiUrl}/auth/login", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        uwr.uploadHandler   = new UploadHandlerRaw(bodyRaw);
        uwr.downloadHandler = new DownloadHandlerBuffer();
        uwr.SetRequestHeader("Content-Type", "application/json");

        yield return uwr.SendWebRequest();

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            feedbackText.text = "Error: " + uwr.error;
            Debug.LogError($"[Auth] Login failed: {uwr.error}");
        }
        else
        {
            feedbackText.text = "Welcome back!";
            Debug.Log($"[Auth] Login succeeded: {uwr.downloadHandler.text}");

            var resp = JsonUtility.FromJson<AuthResponse>(uwr.downloadHandler.text);
            SessionManager.Instance.SetSession(resp.sessionId);
            SceneManager.LoadScene(ConfigSO.Instance.defaultGameSceneName);
        }
    }
}
