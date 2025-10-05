using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LandingHandler))]
public class PassengerPickupHandler : MonoBehaviour
{
    public Passenger PassengerPickedUp {  get; private set; }
    public DestinationsHolder Destinations;
    public TraitManager TraitsManager;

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
    public void Pickup()
    {
        if (CanPickup())
        {
            PassengerPickedUp = landingHandler.LandedOn.WaitingPassenger;
            rocketMovement.DontUseMoveInputs();
            PassengerPickedUp.EnterShip(transform.position);
            Destinations.Unoccupy(landingHandler.LandedOn);
            PassengerPickedUp.Info.Trait.Activate();
        }
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        Pickup();
    }

    private bool CanPickup()
    {   /// Can only pickup if
        /// * Has landed on a destination
        /// * There is a passenger waiting
        /// * You are NOT carryinhg someone already
        /// * Passenger can be picked up
        if (landingHandler.LandedOn == null) return false;
        if (landingHandler.LandedOn.WaitingPassenger == null) return false;
        if (PassengerPickedUp != null) return false;
        if (!landingHandler.LandedOn.WaitingPassenger.CanPickup) return false;

        return true;
    }
}
