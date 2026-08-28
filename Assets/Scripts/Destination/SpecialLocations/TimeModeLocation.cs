using UnityEngine;

public class TimeModeLocation : SpecialLocation
{
    protected override void ShowUI(Rocket rocket)
    {
        rocket.GetTimerModeUIButton().SetActive(true);
    }

    protected override void HideUI(Rocket rocket)
    {
        rocket.GetTimerModeUIButton().SetActive(false);
    }
}
