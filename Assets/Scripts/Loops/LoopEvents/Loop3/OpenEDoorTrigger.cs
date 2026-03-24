using UnityEngine;

public class OpenEDoorTrigger : LoopTrigger
{
    public EventDoor door;
    public AudioSource openAudio;

    protected override void Trigger()
    {
        door.OpenDoor();
        openAudio.volume = 1.2f;
        openAudio.Play();
    }
}
