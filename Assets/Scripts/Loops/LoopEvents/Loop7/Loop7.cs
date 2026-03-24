using UnityEngine;

public class Loop7 : HallwayLoopEvent
{
    public EventDoor door;

    public override void TriggerEvent()
    {
        door.ForceClose();
    }
}
