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
        /// be starting the input, have a destination you landed on, passenger has to be waiting to be pickedup, and currently not carrying
        /// a passenger
        if (!ctx.started) return;
        if (landingHandler.landedOn == null) return;
        if (landingHandler.landedOn.WaitingPassenger == null) return;
        if (PassengerPickedUp != null) return;

        PassengerPickedUp = landingHandler.landedOn.WaitingPassenger;
        rocketMovement.DontUseMoveInputs();
        PassengerPickedUp.EnterShip(transform.position);
    }

    public void ReleasePassenger()
    {
        PassengerPickedUp = null;
    }
}
