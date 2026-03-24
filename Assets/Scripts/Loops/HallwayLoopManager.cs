using UnityEngine;

public class HallwayLoopManager : MonoBehaviour
{
    public static HallwayLoopManager Instance;

    public int currentLoop = 0;

    private HallwayLoopEvent[] events;

    private void Awake()
    {
        Instance = this;
        events = FindObjectsByType<HallwayLoopEvent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void Start()
    {
        TriggerCurrentLoop();
    }

    void TriggerCurrentLoop()
    {
        foreach (HallwayLoopEvent e in events)
        {
            if (e.loopIndex == currentLoop)
            {
                e.TriggerEvent();
            }
        }
    }

    public void NextLoop()
    {
        currentLoop++;
        TriggerCurrentLoop();
    }
}