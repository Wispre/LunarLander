using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LandingHandler))]
public class PassengerPickupHandler : MonoBehaviour
{
    public Passenger PassengerPickedUp {  get; private set; }
    public DestinationsHolder Destinations;
    public TraitManager TraitsManager;

    private RocketMovement rocketMovement;

    private void Awake()
    {
        rocketMovement = GetComponent<RocketMovement>();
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
            rocketMovement.DontUseMoveInputs();
            PassengerPickedUp.EnterShip(transform.position);
            PassengerPickedUp.Info.Trait.Activate();
        }
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;
        Pickup();
    }

    private bool CanPickup()
    {   
        if (PassengerPickedUp != null) return false;

        return true;
    }
}
