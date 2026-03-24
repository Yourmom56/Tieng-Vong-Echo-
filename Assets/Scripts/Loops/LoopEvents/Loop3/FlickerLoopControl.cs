using UnityEngine;

public class FlickerLoopControl : MonoBehaviour
{
    LightFlicker flicker;
    AudioSource flickerAudio;

    void Start()
    {
        flicker = GetComponent<LightFlicker>();
        flickerAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (HallwayLoopManager.Instance.currentLoop < 3)
        {
            if (flicker.enabled)
                flicker.enabled = false;

            if (flickerAudio.isPlaying)
                flickerAudio.Stop();
        }
    }
}