using UnityEngine;

public class BathroomDoor : MonoBehaviour
{
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void OpenDoor()
    {
        anim.SetTrigger("OpenDoor");
    }

    public void CloseDoor()
    {
        anim.SetTrigger("CloseDoor");
    }

    public void AutoCloseDoor()
    {
        anim.SetTrigger("AutoCloseDoor");
    }

    public void BangingDoor()
    {
        anim.SetTrigger("BangingDoor");
    }
    
}