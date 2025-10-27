using UnityEngine;
#if UNITY_2D_LIGHTING
using UnityEngine.Rendering.Universal;
#endif

public class LightSetup : MonoBehaviour
{
#if UNITY_2D_LIGHTING
    void Awake()
    {
        // Create a Global 2D light if none exists
        if (FindObjectOfType<Light2D>() == null)
        {
            var go = new GameObject("Global 2D Light");
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;
        }
    }
#else
    void Awake()
    {
        Debug.LogWarning("2D Lighting package not installed. Install Universal RP + 2D Renderer for Light2D support.");
    }
#endif
}
