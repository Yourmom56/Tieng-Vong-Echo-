using UnityEngine;

public class OpenBDoorTrigger : LoopTrigger
{
    public BathroomDoor door;
    public AudioSource openAudio;
    public GameObject bLight;

    protected override void Trigger()
    {
        door.OpenDoor();
        openAudio.volume = 1.2f;
        openAudio.Play();
        bLight.SetActive(true);
    }
}
