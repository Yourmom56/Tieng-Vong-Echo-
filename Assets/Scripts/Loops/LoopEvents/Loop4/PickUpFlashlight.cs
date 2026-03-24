using UnityEngine;

public class PickUpFlashlight : LoopTrigger
{
    public EventDoor door;
    public GameObject FLmesh;
    public GameObject FLreal;

    protected override void Trigger()
    {
        FLmesh.SetActive(false);
        FLreal.SetActive(true);
        door.OpenDoor();
    }
}
