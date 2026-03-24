using UnityEngine;

public class TriggerAutoCloseDoor : MonoBehaviour
{
    public EventDoor door;
    public AudioSource closeAudio;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            door.AutoCloseDoor();
            closeAudio.pitch = 1.15f;
            closeAudio.volume = 3.1f;
            closeAudio.Play();
        }
    }
}
