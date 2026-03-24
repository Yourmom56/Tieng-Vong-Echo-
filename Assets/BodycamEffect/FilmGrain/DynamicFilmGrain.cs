using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Lepsima.Shaders.AutoExposure;
using System;

public class DynamicFilmGrain : MonoBehaviour
{
    public Volume volume;
    private FilmGrain filmGrain;

    void Start()
    {
        if (volume.profile.TryGet(out filmGrain))
        {
            
        }
    }

    void Update()
    {
        if (filmGrain == null) return;

        float exposure = AutoExposureRendererFeature.GetExposure();

        exposure = Mathf.Clamp(exposure, 0.03f, 0.08f);;
        float t = Mathf.InverseLerp(0.08f, 0.03f, exposure);
        t = Mathf.Pow(t, 2f);

        // Apply grain
        filmGrain.intensity.value = Mathf.Lerp(0.6f, 0.75f, t);
        filmGrain.response.value = Mathf.Lerp(0.7f, 0.6f, t);
    }
}