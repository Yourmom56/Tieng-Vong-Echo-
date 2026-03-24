using UnityEngine;

public class Loop2 : HallwayLoopEvent
{
    public EventDoor door;

    public override void TriggerEvent()
    {
        door.ForceClose();
    }
}
