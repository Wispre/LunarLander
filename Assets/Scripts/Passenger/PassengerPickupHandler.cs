using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LandingHandler))]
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
            //destination.Arrive();
            ReleasePassenger();
        }
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        /// be starting the input, have a destination you landed on, passenger has to be waiting to be pickedup, and currently not carrying
        /// a passenger
        if (!ctx.started) return;
        if (landingHandler.LandedOn == null) return;
        if (landingHandler.LandedOn.WaitingPassenger == null) return;
        if (PassengerPickedUp != null) return;

        PassengerPickedUp = landingHandler.LandedOn.WaitingPassenger;
        rocketMovement.DontUseMoveInputs();
        PassengerPickedUp.EnterShip(transform.position);
        landingHandler.LandedOn.Pickup();
    }

    public void ReleasePassenger()
    {
        PassengerPickedUp = null;
    }
}
