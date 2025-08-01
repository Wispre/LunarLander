using System.Collections;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;

    public void Arrive()
    {
        Debug.Log($"Arrived at {DestinationName}");
    }
}
