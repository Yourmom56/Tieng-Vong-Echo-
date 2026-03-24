using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    private Light lightSource;

    public float minIntensity = 0.8f;
    public float maxIntensity = 1.6f;

    public float flickerSpeed = 5f;

    private float noiseOffset;

    void Start()
    {
        lightSource = GetComponent<Light>();
        noiseOffset = Random.Range(0f, 100f); // prevents all lights flickering the same
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, noiseOffset);

        lightSource.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        if (Random.value < 0.002f)
        {
            lightSource.intensity *= 0.3f;
        }
    }
}