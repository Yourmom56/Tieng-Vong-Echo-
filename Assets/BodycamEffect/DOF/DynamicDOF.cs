using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DynamicDOF : MonoBehaviour
{
    public Volume volume;
    public float maxDistance = 15f;
    public LayerMask focusLayer;
    [SerializeField] private float focusSpeed = 6f;
    [SerializeField] private float refocusDelay = 0.25f;
    [SerializeField] private float maxFocusSpeed = 20f;

    private DepthOfField depthOfField;
    private RaycastHit hit;
    private float currentVelocity;
    private float refocusTimer;

    void Start()
    {
        if (volume == null)
        {
            Debug.LogError("Volume not assigned!");
            return;
        }

        if (!volume.profile.TryGet(out depthOfField))
        {
            Debug.LogError("No DepthOfField found!");
        }
    }

    void Update()
    {
        if (depthOfField == null) return;

        bool didHit = Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            maxDistance,
            focusLayer
        );

        float targetDistance = didHit ? hit.distance : maxDistance;
        
        if (!didHit)
        {
            refocusTimer += Time.deltaTime;
        }
        else
        {
            refocusTimer = 0f;
        }

        float currentFocus = depthOfField.focusDistance.value;

        if (refocusTimer < refocusDelay && !didHit)
        {
            targetDistance = currentFocus;
        }
        depthOfField.focusDistance.value = Mathf.SmoothDamp(
            currentFocus,
            targetDistance,
            ref currentVelocity,
            1f / focusSpeed,
            maxFocusSpeed
        );
    }
}