using UnityEngine;

public class PassengerDeliveredHandler : MonoBehaviour
{
    public static PassengerDeliveredHandler Instance;

    public DestinationsHolder DestinationHolder;
    public Passenger CurrentPassenger;

    public void Arrived(Passenger passenger, Destination destination, Vector3 landingSpot)
    {
        //if delivering at the right spot then do this

        DestinationHolder.Unoccupy(passenger.Info.ArriveAt);
        passenger.Arrive(destination, landingSpot);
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
