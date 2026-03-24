using UnityEngine;
using System.Collections;

public class OpenTV : LoopTrigger
{
    public GameObject quadTV;
    public AudioSource openAudio;

    protected override void Trigger()
    {
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        openAudio.volume = 2.5f;
        openAudio.Play();
        yield return new WaitForSeconds(0.07f);
        quadTV.SetActive(true);
    }
}