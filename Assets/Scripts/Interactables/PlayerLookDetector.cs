using UnityEngine;

public class PlayerLookDetector : MonoBehaviour
{
    public float distance = 4f;
    public FirstPersonController controller;

    ZoomInteractable current;

    void Update()
    {
        // Only work while zooming
        if (!controller.IsZoomed())
        {
            if (current != null)
            {
                current.ResetLook();
                current = null;
            }
            return;
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            ZoomInteractable interact = hit.collider.GetComponent<ZoomInteractable>();

            if (interact != null)
            {
                current = interact;
                current.LookAt();
                return;
            }
        }

        if (current != null)
        {
            current.ResetLook();
            current = null;
        }
    }
}