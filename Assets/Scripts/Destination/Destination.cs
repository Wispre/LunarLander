using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;
    public Transform SpawnPoint;
    public bool CanRefuel;
    public Passenger WaitingPassenger { get; set; }

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);

    public void Arrive(Destination arrivedAt, Passenger passenger, Vector3 landingSpot)
    {
        DeliverPassenger(passenger, arrivedAt, landingSpot);

        ShowDestinationOptions();
    }

    public Vector3 GetCoordinates()
    {
        return transform.position + offset;
    }

    private void DeliverPassenger(Passenger passenger, Destination arrivedAt, Vector3 landingSpot)
    {
        if (passenger != null && passenger.Info.ArriveAt == arrivedAt)
        {
            passenger.Arrive(arrivedAt, landingSpot);
        }
    }

    private void ShowDestinationOptions()
    {

    }
}
