using UnityEngine;

public class EventDoor : MonoBehaviour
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

    public void ForceClose()
    {
        anim.Play("EDoorClosed", 0, 0);
    }

    public void ForceOpen()
    {
        anim.Play("EDoorOpened", 0, 0);
    }
}