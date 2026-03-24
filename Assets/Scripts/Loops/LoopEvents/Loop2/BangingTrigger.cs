using UnityEngine;

public class BangingTrigger : LoopTrigger
{
    public DoorBangController bangController;
    public GameObject stopBangTrigger;

    protected override void Trigger()
    {
        bangController.StartBanging();
        stopBangTrigger.SetActive(true);
    }
}