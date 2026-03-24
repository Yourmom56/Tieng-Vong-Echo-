using UnityEngine;
using System.Collections;

public class ZoomPicBathtub : ZoomInteractable
{
    public GameObject Words;
    public GameObject monsterTrigger;

    public Texture PicBlur;
    public Texture PicShow;

    public AudioSource whisperAudio;

    float redFadeTime = 3.5f;

    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.mainTexture = PicBlur;
        monsterTrigger.SetActive(false);
    }

    protected override void OnLookStart()
    {
        whisperAudio.Play();
    }

    protected override void TriggerEvent()
    {
        rend.material.mainTexture = PicShow;
        monsterTrigger.SetActive(true);
        Words.SetActive(true);
        StartCoroutine(FadeToRed());
    }

    IEnumerator FadeToRed()
    {
        Color startColor = rend.material.color;
        Color targetColor = Color.red;

        float t = 0f;

        while (t < redFadeTime)
        {
            t += Time.deltaTime;

            rend.material.color = Color.Lerp(startColor, targetColor, t / redFadeTime);

            yield return null;
        }

        rend.material.color = targetColor;
    }
}