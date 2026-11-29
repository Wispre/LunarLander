public class GarageLocation : SpecialLocation
{
    protected override void ShowUI(Rocket rocket)
    {
        rocket.OpenGarage();
    }
    protected override void HideUI(Rocket rocket)
    {
        rocket.CloseGarage();
    }
}
