using UnityEngine;
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class TypingSfx : MonoBehaviour
{
    public TMP_InputField input;
    AudioSource src;
    float nextPlay = 0f;
    public float minInterval = 0.05f; // 50ms between blips

    void Awake() => src = GetComponent<AudioSource>();

    void OnEnable() => input.onValueChanged.AddListener(OnType);
    void OnDisable() => input.onValueChanged.RemoveListener(OnType);

    void OnType(string text)
    {
        if (Time.time < nextPlay) return;
        src.PlayOneShot(src.clip);
        nextPlay = Time.time + minInterval;
    }
}
