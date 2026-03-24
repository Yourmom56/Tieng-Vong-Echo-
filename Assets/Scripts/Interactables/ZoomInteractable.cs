using UnityEngine;

public class ZoomInteractable : MonoBehaviour
{
    public float lookTime = 2f;
    public float lookStartDelay = 1f;

    float timer = 0f;
    bool triggered = false;
    bool startedLook = false;

    public void LookAt()
    {
        if (triggered) return;

        timer += Time.deltaTime;

        if (!startedLook && timer >= lookStartDelay)
        {
            startedLook = true;
            OnLookStart();
        }

        if (timer >= lookTime)
        {
            triggered = true;
            TriggerEvent();
        }
    }

    public void ResetLook()
    {
        timer = 0f;
        startedLook = false;
    }

    protected virtual void OnLookStart() { }

    protected virtual void TriggerEvent() { }
}