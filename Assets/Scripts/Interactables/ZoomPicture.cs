using UnityEngine;

public class ZoomPicture : ZoomInteractable
{
    public Texture closedEye;
    public Texture promptE;
    public Texture openEye;
    public EventDoor door;
    public GameObject knockTrigger;

    public AudioSource openDoor;
    public AudioSource whisperAudio;

    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.mainTexture = closedEye;
    }

    public void ShowPrompt()
    {
        rend.material.mainTexture = promptE;
    }

    protected override void OnLookStart()
    {
        whisperAudio.Play();
        door.OpenDoor();
        knockTrigger.SetActive(true);
    }

    protected override void TriggerEvent()
    {
        rend.material.mainTexture = openEye;
        openDoor.volume = 1.2f;
        openDoor.Play();
    }
}