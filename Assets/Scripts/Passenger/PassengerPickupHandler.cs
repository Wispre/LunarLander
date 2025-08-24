using UnityEngine;
using UnityEngine.InputSystem;

public class PassengerPickupHandler : MonoBehaviour
{
    private RocketMovement rocketMovement;
    private LandingHandler landingHandler;
    public Passenger PassengerPickedUp {  get; private set; }

    private void Awake()
    {
        rocketMovement = GetComponent<RocketMovement>();
        landingHandler = GetComponent<LandingHandler>();
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (ctx.started && landingHandler.landedOn != null && landingHandler.landedOn.WaitingPassenger != null)
        {

            var passenger = landingHandler.landedOn.WaitingPassenger;
            PassengerPickedUp = passenger;
            rocketMovement.DontUseMoveInputs();
            passenger.EnterShip(transform.position);
        }
    }

    public void ReleasePassenger()
    {
        PassengerPickedUp = null;
    }
}
