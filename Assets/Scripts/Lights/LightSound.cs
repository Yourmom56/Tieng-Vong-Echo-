using UnityEngine;

public class LightSound : MonoBehaviour
{
    Light targetLight;
    AudioSource audioSource;

    void Start()
    {
        targetLight = GetComponent<Light>();
        audioSource = GetComponent<AudioSource>();

        audioSource.loop = true;
    }

    void Update()
    {
        if (targetLight.enabled)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}