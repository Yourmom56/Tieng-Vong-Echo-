using UnityEngine;
using System.Collections;

public class MonsterRunTrigger : LoopTrigger
{
    public GameObject openEDoorTrigger;
    public GameObject bLight;
    public GameObject flickerLight;
    public GameObject monster;
    public AudioSource lightBreak;
    public AudioSource flickerAudio;
    public AudioSource footStep;
    public AudioSource jumpscareAudio;
    public AudioSource monsterRunning;

    LightFlicker flicker;
    Light lightSource;

    protected override void Trigger()
    {
        if (HallwayLoopManager.Instance.currentLoop < 3)
            return;
        StartCoroutine(LightBreakSequence());
        openEDoorTrigger.SetActive(true);
    }

    IEnumerator LightBreakSequence()
    {
        monster.SetActive(true);
        footStep.volume = 4f;
        footStep.Play();
        yield return new WaitForSeconds(0.6f);
        monster.GetComponent<MonsterRunner>().Run();
        monsterRunning.volume = 1.5f;
        monsterRunning.Play();
        jumpscareAudio.Play();

        flickerLight.GetComponent<LightFlicker>().enabled = true;
        if (!flickerAudio.isPlaying)
        {
            flickerAudio.pitch = 1.25f;
            flickerAudio.Play();
        }
        flicker = bLight.GetComponent<LightFlicker>();
        lightSource = bLight.GetComponent<Light>();

        flicker.flickerSpeed = 25f;
        flicker.minIntensity = 0.1f;
        flicker.maxIntensity = 2.2f;

        yield return new WaitForSeconds(2f);
        lightBreak.Play();
        yield return new WaitForSeconds(0.07f);
        lightSource.enabled = false;
    }
}