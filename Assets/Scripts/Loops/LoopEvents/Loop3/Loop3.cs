using UnityEngine;

public class Loop3 : HallwayLoopEvent
{
    public EventDoor door;
    public PictureFallTrigger pictureTrigger;

    public override void TriggerEvent()
    {
        door.ForceOpen();
        pictureTrigger.ResetPicture();
    }
}