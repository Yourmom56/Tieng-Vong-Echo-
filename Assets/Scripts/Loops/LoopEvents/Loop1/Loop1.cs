using UnityEngine;

public class Loop1 : HallwayLoopEvent
{
    public EventDoor door;
    public GameObject Picture;
    public override void TriggerEvent()
    {
        door.ForceClose();
        Picture.SetActive(true);
    }
}
