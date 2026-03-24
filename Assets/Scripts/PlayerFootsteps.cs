using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;

    public float walkStepDelay = 0.5f;
    public float sprintStepDelay = 0.3f;

    private float stepTimer;

    // Reference to your controller
    public FirstPersonController controller;

    void Update()
    {
        if (controller == null) return;

        if (!controller.IsWalking() || !controller.IsGrounded())
            return;

        float delay = controller.IsSprinting() ? sprintStepDelay : walkStepDelay;

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            PlayFootstep();
            stepTimer = delay + Random.Range(-0.05f, 0.05f);
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        int index = Random.Range(0, footstepClips.Length);
        footstepSource.pitch = Random.Range(0.95f, 1.05f);
        footstepSource.PlayOneShot(footstepClips[index]);
    }
}