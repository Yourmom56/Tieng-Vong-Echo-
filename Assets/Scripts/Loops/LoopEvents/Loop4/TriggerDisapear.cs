using UnityEngine;
using System.Collections;

public class TriggerDisapear : LoopTrigger
{
    public GameObject monster;
    public GameObject normalLight;
    public GameObject flickerLight;

    public Renderer normalLightModel;
    public Renderer flickerLightModel;  

    public AudioSource bulbBreak;


    protected override void Trigger()
    {
        StartCoroutine(Disappear());
    }

    IEnumerator Disappear()
    {
        bulbBreak.Play();
        yield return new WaitForSeconds(0.07f);
        monster.SetActive(false);
        normalLight.SetActive(false);
        flickerLight.SetActive(false);

        DisableEmission(normalLightModel);
        DisableEmission(flickerLightModel);
    }

    void DisableEmission(Renderer rend)
    {
        foreach (Material mat in rend.materials)
        {
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }
    }
}
