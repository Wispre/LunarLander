using UnityEngine;

public class RefuelLocation : MonoBehaviour
{
    [SerializeField] private Destination destination;
    [SerializeField] private FuelAddedData fuelPrice;

    private void OnEnable()
    {
        destination.OnlandedLocal += DisplayRefuelUI;
        destination.OnLeftLocal += HideRefuelUI;
    }

    private void OnDisable()
    {
        destination.OnlandedLocal -= DisplayRefuelUI;
        destination.OnLeftLocal -= HideRefuelUI;
    }

    private void DisplayRefuelUI(Rocket rocket)
    {
        rocket.AllowRefueling(fuelPrice);
    }

    private void HideRefuelUI(Rocket rocket)
    {
        rocket.DisAllowRefueling();
    }
}
