using UnityEngine;

public class CLoseEDoorTrigger : LoopTrigger
{
    public EventDoor door;
    public GameObject BDoorTrigger;
    public AudioSource closeAudio;

    protected override void Trigger()
    {
        door.CloseDoor();
        closeAudio.volume = 2f;
        closeAudio.pitch = 1f;
        closeAudio.Play();
        BDoorTrigger.SetActive(true);
    }
}
