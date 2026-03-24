using UnityEngine;

public class LoopTrigger : MonoBehaviour
{
    public int loopIndex;

    protected bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        if (HallwayLoopManager.Instance.currentLoop != loopIndex) return;

        triggered = true;

        Trigger();
    }

    protected virtual void Trigger()
    {

    }
}