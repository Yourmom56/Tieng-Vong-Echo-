using UnityEngine;
using System.Collections;

public class KnockingTrigger : LoopTrigger
{
    public AudioSource knockingAudio;

    protected override void Trigger()
    {
        StartCoroutine(PlayKnockTwice());
    }

    IEnumerator PlayKnockTwice()
    {
        knockingAudio.pitch = Random.Range(0.75f, 0.85f);
        knockingAudio.Play();
        yield return new WaitForSeconds(knockingAudio.clip.length + 0.8f);

        knockingAudio.Play();
    }
}