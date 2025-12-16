using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlickerLight : MonoBehaviour
{
    public Light2D light2D;
    public float baseIntensity = 1f;
    public float flickerAmount = 0.3f;
    public float flickerSpeed = 8f;

    void Awake()
    {
        if (light2D == null) light2D = GetComponent<Light2D>();
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        light2D.intensity = baseIntensity + (noise - 0.5f) * flickerAmount;
    }
}
