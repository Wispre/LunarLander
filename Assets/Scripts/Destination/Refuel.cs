using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class Refuel : MonoBehaviour
{
    public float Speed;

    private bool refueling;
    private Coroutine refuelCO;

    public void HandleRefueling()
    {

    }

    private IEnumerator StartRefueling()
    {
/*        while(Gas < 100)
        {
            Gas += Speed * Time.deltaTime;
            yield return null;
        }*/

        Debug.Log("Gas is FULL!");

        yield return null;
    }
}
