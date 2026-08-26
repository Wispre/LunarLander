public class RefuelLocation : SpecialLocation
{
    protected override void ShowUI(Rocket rocket)
    {
        rocket.AllowRefueling(amountCost);
    }

    protected override void HideUI(Rocket rocket)
    {
        rocket.DisAllowRefueling();
    }
}
