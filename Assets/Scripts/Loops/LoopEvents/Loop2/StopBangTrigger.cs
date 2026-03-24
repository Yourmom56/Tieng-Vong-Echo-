using UnityEngine;

public class StopBangTrigger : LoopTrigger
{
    public DoorBangController bangController;
    public GameObject stopBreatheTrigger;
    public EventDoor door;

    protected override void Trigger()
    {
        bangController.RequestStop();
        bangController.StartBreathing();
        stopBreatheTrigger.SetActive(true);
        door.OpenDoor();
    }
}