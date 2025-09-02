using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class Refuel : MonoBehaviour
{
    public float Speed;
    public float Gas;

    private LandingHandler landingHandler;
    private bool refueling;
    private Coroutine refuelCO;

    private void Awake()
    {
        landingHandler = GetComponent<LandingHandler>();
        Gas = 100f;
    }

    public void HandleRefueling(InputAction.CallbackContext ctx)
    {
        if (landingHandler.LandedOn == null || !landingHandler.LandedOn.CanRefuel) return;

        if (ctx.started && landingHandler.LandedOn != null && refuelCO == null)
        {
            Debug.Log("starting refuel");
            refueling = true;
            refuelCO = StartCoroutine(StartRefueling());
            
        }
        else if (ctx.canceled && refueling)
        {
            Debug.Log("stopping refuel");
            refueling = false;
            StopCoroutine(refuelCO);
            refuelCO = null;
        }
    }

    private IEnumerator StartRefueling()
    {
        while(Gas < 100)
        {
            Gas += Speed * Time.deltaTime;
            yield return null;
        }

        Debug.Log("Gas is FULL!");

        yield return null;
    }
}
