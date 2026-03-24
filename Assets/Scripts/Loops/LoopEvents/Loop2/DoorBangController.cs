using UnityEngine;
using System.Collections;

public class DoorBangController : MonoBehaviour
{
    public AudioSource bangAudio;
    public float minDelay = 0.6f;
    public float maxDelay = 1.5f;

    public AudioSource breathingAudio;
    public float breathingStartVolume = 0.15f;
    public float breathingTargetVolume = 0.8f;
    public float breathingFadeTime = 2.5f;

    public BathroomDoor bathroomDoor;
    public Animator doorAnimator;

    bool bangingActive = false;
    bool breathingActive = false;
    bool stopRequested = false;
    bool breathingFadedOnce = false;

    public void StartBanging()
    {
        if (bangingActive) return;

        bangingActive = true;
        stopRequested = false;

        StartCoroutine(BangLoop());
    }

    IEnumerator BangLoop()
    {
        while (bangingActive)
        {
            bangAudio.volume = 2f;

            float pitch = Random.Range(0.9f, 1.5f);
            bangAudio.pitch = pitch;

            // Match animation speed to sound pitch
            doorAnimator.speed = pitch;

            // Play sound
            bangAudio.Play();

            // Trigger animation
            bathroomDoor.BangingDoor();

            // Wait for actual playback time
            yield return new WaitForSeconds(bangAudio.clip.length / pitch);

            if (stopRequested)
            {
                bangingActive = false;
                yield break;
            }

            // Random pause between bang cycles
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }

    public void RequestStop()
    {
        stopRequested = true;
    }

    public void StartBreathing()
    {
        if (breathingActive) return;

        breathingActive = true;

        StartCoroutine(BreathingLoop());
    }

    IEnumerator BreathingLoop()
    {
        while (breathingActive)
        {
            breathingAudio.pitch = Random.Range(0.9f, 1.05f);

            if (!breathingFadedOnce)
            {
                breathingAudio.volume = breathingStartVolume;
                breathingAudio.Play();

                float t = 0;

                while (t < breathingFadeTime)
                {
                    t += Time.deltaTime;

                    breathingAudio.volume = Mathf.Lerp(
                        breathingStartVolume,
                        breathingTargetVolume,
                        t / breathingFadeTime
                    );

                    yield return null;
                }

                breathingAudio.volume = breathingTargetVolume;
                breathingFadedOnce = true;
            }
            else
            {
                breathingAudio.volume = breathingTargetVolume;
                breathingAudio.Play();
            }

            yield return new WaitForSeconds(breathingAudio.clip.length);

            if (!breathingActive)
                yield break;

            yield return new WaitForSeconds(Random.Range(0.5f, 1f));
        }
    }

    public void StopBreathing()
    {
        breathingActive = false;

        StopAllCoroutines();
        breathingAudio.Stop();
    }
}