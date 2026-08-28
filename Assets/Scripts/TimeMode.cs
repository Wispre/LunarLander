using UnityEngine;

public class TimeMode : MonoBehaviour
{
    [SerializeField] private RefuelButton refuelButton;
    [SerializeField] private RepairButton repairButton;

    public void StartMode()
    {
        RepairAndFuelFree();
    }

    private void RepairAndFuelFree()
    {
        refuelButton.SetupCost(new AmountCost(refuelButton.amountPerTick, 0));
        repairButton.SetupCost(new AmountCost(repairButton.amountPerTick, 0));
    }
}
