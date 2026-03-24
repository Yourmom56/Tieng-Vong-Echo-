using System.Collections;
using UnityEngine;

public class TriggerDoorController : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private Rigidbody playerRB;
    [SerializeField] private MonoBehaviour playerController;
    [SerializeField] private AudioSource closeAudio;
    [SerializeField] private AudioSource openAudio;
    [SerializeField] private AudioClip openDoorClip;
    [SerializeField] private AudioClip creakClip;

    [SerializeField] float moveDuration = 0.9f;
    [SerializeField] private float closeDelay = 1f;
    [SerializeField] private float rotateSpeed = 6f;
    [SerializeField] private Transform movePoint;

    bool isRunning = false;

    private void OnTriggerStay(Collider other)
    {
        if (isRunning) return;
        if (!other.CompareTag("Player")) return;

        Vector3 toDoor = transform.position - other.transform.position;
        toDoor.y = 0f;
        toDoor.Normalize();

        Vector3 playerForward = other.transform.forward;
        playerForward.y = 0f;
        playerForward.Normalize();

        float dot = Vector3.Dot(playerForward, toDoor);

        if (dot < 0.75f) return;

        StartCoroutine(DoorSequence());
    }

    IEnumerator DoorSequence()
    {
        isRunning = true;

        playerController.enabled = false;

        openAudio.pitch = doorAnimator.speed;
        openAudio.PlayOneShot(openDoorClip, 1.25f);
        StartCoroutine(PlayCreak());

        // direction toward door
        Vector3 dirToDoor = movePoint.position - playerRB.transform.position;
        dirToDoor.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(dirToDoor);

        while (Quaternion.Angle(playerRB.transform.rotation, targetRotation) > 1f)
        {
            playerRB.transform.rotation = Quaternion.RotateTowards(playerRB.transform.rotation,targetRotation,rotateSpeed * 360 * Time.deltaTime);
            yield return null;
        }

        playerRB.transform.rotation = targetRotation;
        playerRB.linearVelocity = new Vector3(0, playerRB.linearVelocity.y, 0);

    
        Vector3 doorForward = movePoint.forward;
        Vector3 offset = playerRB.transform.position - movePoint.position;
        float forwardOffset = Vector3.Dot(offset, doorForward);

        float rightOffset = 0.04f;

        Vector3 targetCenter = movePoint.position + doorForward * forwardOffset + movePoint.right * rightOffset;
        targetCenter.y = playerRB.transform.position.y;

        float centerTimer = 0f;
        Vector3 centerStart = playerRB.transform.position;
        while (centerTimer < 0.12f)
        {
            playerRB.transform.position = Vector3.Lerp(centerStart,targetCenter,centerTimer / 0.12f);
            centerTimer += Time.deltaTime;
            yield return null;
        }

        playerRB.transform.position = targetCenter;
        doorAnimator.SetTrigger("DoorOpen");

        yield return new WaitForSeconds(0.1f);
        Vector3 startPos = playerRB.transform.position;
        Vector3 endPos = movePoint.position;
        endPos.y = startPos.y;

        float travelTime = moveDuration;
        float t = 0f;

        Quaternion startRot = playerRB.transform.rotation;

        while (t < travelTime)
        {
            float normalized = t / travelTime;

            // smoother cinematic easing
            float smooth = Mathf.SmoothStep(0f, 1f, normalized);

            playerRB.transform.position = Vector3.Lerp(startPos, endPos, smooth);

            float lean = Mathf.Sin(normalized * Mathf.PI) * 6f;

            Quaternion tilt =
                Quaternion.AngleAxis(lean, playerRB.transform.forward) *
                Quaternion.AngleAxis(lean * 0.5f, playerRB.transform.up);

            playerRB.transform.rotation = startRot * tilt;

            t += Time.deltaTime;
            yield return null;
        }

        Vector3 settleStart = playerRB.transform.position;
        Vector3 settleEnd = endPos + movePoint.forward * 0.025f;

        float settleTime = 0.12f;
        float s = 0f;

        while (s < settleTime)
        {
            float n = s / settleTime;

            float ease = 1f - Mathf.Pow(1f - n, 3f); // smooth deceleration

            playerRB.transform.position = Vector3.Lerp(settleStart, settleEnd, ease);

            s += Time.deltaTime;
            yield return null;
        }

        // slide back slightly to final position
        settleStart = playerRB.transform.position;
        settleEnd = endPos;
        s = 0f;
        Quaternion rotStart = playerRB.transform.rotation;

        while (s < 0.08f)
        {
            float n = s / 0.08f;
            float ease = 1f - Mathf.Pow(1f - n, 3f);
            playerRB.transform.position = Vector3.Lerp(settleStart, settleEnd, ease);
            playerRB.transform.rotation = Quaternion.Slerp(rotStart, startRot, ease);

            s += Time.deltaTime;
            yield return null;
        }

        playerRB.linearVelocity = new Vector3(0, playerRB.linearVelocity.y, 0);
        yield return new WaitForSeconds(closeDelay);
        doorAnimator.SetTrigger("DoorClose");
        closeAudio.volume = 2.4f;
        closeAudio.Play();

        playerController.enabled = true;
        isRunning = false;
    }

    IEnumerator PlayCreak()
    {
        yield return new WaitForSeconds(0.15f);

        openAudio.pitch = doorAnimator.speed;
        openAudio.PlayOneShot(creakClip, 1.35f);
    }
}