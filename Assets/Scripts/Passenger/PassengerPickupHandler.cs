using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LandingHandler))]
public class PassengerPickupHandler : MonoBehaviour
{
    public Passenger PassengerPickedUp {  get; private set; }
    public DestinationsHolder Destinations;

    private RocketMovement rocketMovement;
    private LandingHandler landingHandler;

    private void Awake()
    {
        rocketMovement = GetComponent<RocketMovement>();
        landingHandler = GetComponent<LandingHandler>();
    }

    private void OnEnable()
    {
        landingHandler.OnLanded += Landing;
    }

    private void OnDisable()
    {
        landingHandler.OnLanded -= Landing;
    }

    private void Landing(Destination destination)
    {
        if (PassengerPickedUp == null) return;

        if (PassengerPickedUp.Info.ArriveAt == destination)
        {
            PassengerPickedUp.gameObject.SetActive(true);
            PassengerPickedUp.Arrive(destination, transform.position);
            PassengerPickedUp = null;
        }
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        if (landingHandler.LandedOn == null) return;
        if (landingHandler.LandedOn.WaitingPassenger == null) return;
        if (PassengerPickedUp != null) return;

        PassengerPickedUp = landingHandler.LandedOn.WaitingPassenger;
        rocketMovement.DontUseMoveInputs();
        PassengerPickedUp.EnterShip(transform.position);
        
        Destinations.Unoccupy(landingHandler.LandedOn);
    }
}
