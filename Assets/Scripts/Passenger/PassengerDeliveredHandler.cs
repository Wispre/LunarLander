using UnityEngine;

public class PassengerDeliveredHandler : MonoBehaviour
{
    public static PassengerDeliveredHandler Instance;

    public DestinationsHolder DestinationHolder;

    public void Arrived(Passenger passenger)
    {
        DestinationHolder.Unoccupy(passenger.info.ArriveAt);

    }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
}
