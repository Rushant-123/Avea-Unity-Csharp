using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 1.5f;
    public float popHeight = 0.3f;
    public float popDuration = 0.1f;

    private Vector3 initialPos;

    void Start()
    {
        GetComponent<AudioSource>()?.Play();
        initialPos = transform.position;
        StartCoroutine(PopUpEffect());
        Destroy(gameObject, lifetime);
    }

    private System.Collections.IEnumerator PopUpEffect()
    {
        float t = 0;
        Vector3 start = initialPos;
        Vector3 end = initialPos + Vector3.up * popHeight;

        while (t < popDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, t / popDuration);
            yield return null;
        }

        transform.position = end;
    }
}
