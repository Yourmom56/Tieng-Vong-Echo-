using UnityEngine;

public class StopBreathingTrigger : LoopTrigger
{
    public DoorBangController bangController;

    protected override void Trigger()
    {
        bangController.StopBreathing();
    }
}