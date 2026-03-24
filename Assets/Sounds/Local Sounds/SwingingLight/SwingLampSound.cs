using UnityEngine;

public class SwingLampSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip swing1;
    public AudioClip swing2;

    public void PlaySwingSound()
    {
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        if (Random.value > 0.5f)
            audioSource.PlayOneShot(swing1, 2.2f);
        else
            audioSource.PlayOneShot(swing2, 2.2f);
    }
}