using UnityEngine;

public class Loop6 : HallwayLoopEvent
{
    public EventDoor door;

    public override void TriggerEvent()
    {
        door.ForceClose();
    }
}
