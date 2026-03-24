using UnityEngine;

public class Loop5 : HallwayLoopEvent
{
    public EventDoor door;
    public DemoEndUI end;


    public override void TriggerEvent()
    {
        door.ForceClose();
        end.ShowEndScreen();
    }
}
