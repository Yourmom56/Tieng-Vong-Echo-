using UnityEngine;

public class PictureFallTrigger : LoopTrigger
{
    public Transform picture;
    public Transform fallTarget;
    public ZoomPicture zoomPicture;
    public AudioSource pictureAudio;

    Vector3 originalPosition;
    Quaternion originalRotation;

    private void Start()
    {
        originalPosition = picture.position;
        originalRotation = picture.rotation;
    }

    protected override void Trigger()
    {
        picture.position = fallTarget.position;
        picture.rotation = fallTarget.rotation;

        pictureAudio.Play();
        zoomPicture.ShowPrompt();
    }

    public void ResetPicture()
    {
        picture.position = originalPosition;
        picture.rotation = originalRotation;
        triggered = false;
    }
}