using UnityEngine;

public class Passenger : MonoBehaviour
{
    private PassengerData info;

    public void AddData(PassengerData data)
    {
        this.info = data;
    }
}
