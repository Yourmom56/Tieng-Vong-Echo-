using UnityEngine;

public class ChandelierSwing : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] swingSounds;

    public void PlaySwingSound()
    {
        if (swingSounds.Length == 0) return;

        audioSource.pitch = Random.Range(0.5f, 0.65f);

        int randomIndex = Random.Range(0, swingSounds.Length);
        audioSource.PlayOneShot(swingSounds[randomIndex], Random.Range(0.7f, 0.85f));
    }
}