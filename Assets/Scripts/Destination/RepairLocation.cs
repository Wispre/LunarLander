using UnityEngine;

public class RepairLocation : MonoBehaviour
{
    [SerializeField] private Destination destination;
    [SerializeField] private AmountCost repairPrice;

    private void OnEnable()
    {
        destination.OnlandedLocal += DisplayRepairUI;
        destination.OnLeftLocal += HideRepairUI;
    }

    private void OnDisable()
    {
        destination.OnlandedLocal -= DisplayRepairUI;
        destination.OnLeftLocal -= HideRepairUI;
    }

    private void DisplayRepairUI(Rocket rocket)
    {
        rocket.AllowRepairing(repairPrice);
    }

    private void HideRepairUI(Rocket rocket)
    {
        rocket.DisallowRepairing();
    }
}
