using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BodycamVignette : MonoBehaviour
{
    public Volume globalVolume;
    public Rigidbody playerRB;

    public float vignetteShakeSpeed = 3f;
    public float vignetteShakeAmount = 0.02f;

    private Vignette vignette;
    private float vignetteSeed;
    private float baseIntensity;

    void Start()
    {
        if (globalVolume.profile.TryGet(out vignette))
        {
            baseIntensity = vignette.intensity.value;
            vignetteSeed = Random.Range(0f, 100f);
        }
    }

    void Update()
    {
        if (vignette == null || playerRB == null) return;

        float speed = playerRB.linearVelocity.sqrMagnitude;
        float currentShakeSpeed = speed > 0.1f ? 7f : 3f;
        float movementMultiplier = speed > 0.1f ? 1.6f : 0.6f;

        float noise = Mathf.PerlinNoise(vignetteSeed, Time.time * currentShakeSpeed) - 0.5f;

        vignette.intensity.value = baseIntensity + noise * vignetteShakeAmount * movementMultiplier;
    }
}