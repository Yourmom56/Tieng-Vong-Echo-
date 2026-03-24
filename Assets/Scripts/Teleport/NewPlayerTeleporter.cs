using UnityEngine;

public class NewPlayerTeleporter : MonoBehaviour
{
    public Transform TeleportZoneObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            Transform player = other.transform;

            // keep offset
            Vector3 localPos = transform.InverseTransformPoint(player.position);
            player.position = TeleportZoneObject.TransformPoint(localPos);

            float rotDiff = TeleportZoneObject.eulerAngles.y - transform.eulerAngles.y;

            FirstPersonController fpc = other.GetComponent<FirstPersonController>();
            if (fpc != null)
            {
                fpc.SyncYawToTransform();
                fpc.AddYawRotation(rotDiff);
            }

            if (cc != null) cc.enabled = true;
            HallwayLoopManager.Instance.NextLoop();
        }
    }
}