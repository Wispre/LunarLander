public class RepairLocation : SpecialLocation
{
    protected override void ShowUI(Rocket rocket)
    {
        rocket.AllowRepairing(amountCost);
    }

    protected override void HideUI(Rocket rocket)
    {
        rocket.DisallowRepairing();
    }
}
