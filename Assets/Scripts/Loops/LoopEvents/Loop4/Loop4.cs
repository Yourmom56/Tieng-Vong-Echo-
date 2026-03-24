using UnityEngine;

public class Loop4 : HallwayLoopEvent
{
    public BathroomDoor Bdoor;
    public EventDoor Edoor;
    public GameObject wall;
    public GameObject backOfHallway;
    public GameObject hangingLight;
    public GameObject flickerLightObj;
    public GameObject monster;

    private LightFlicker flicker;
    private Light lightSource;

    public override void TriggerEvent()
    {
        Edoor.ForceClose();
        Bdoor.CloseDoor();
        wall.SetActive(false);
        backOfHallway.SetActive(true);
        hangingLight.SetActive(false);
        monster.SetActive(true);

        flicker = flickerLightObj.GetComponent<LightFlicker>();
        lightSource = flickerLightObj.GetComponent<Light>();

        flicker.flickerSpeed = 9f;
        flicker.minIntensity = -0.13f;
        flicker.maxIntensity = 0.3f;
    }
}