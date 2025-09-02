using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;
    public Transform SpawnPoint;
    public bool CanRefuel;
    public Passenger WaitingPassenger { get; private set; }

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);

    public void AddWaitingPassenger(Passenger passenger)
    {
        WaitingPassenger = passenger;
    }

    public void RemoveWaitingPassenger()
    {
        WaitingPassenger = null;
    }

    public Vector3 GetCoordinates()
    {
        return transform.position + offset;
    }
}
