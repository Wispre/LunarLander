using UnityEngine;
using UnityEngine.InputSystem;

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
    public void Pickup()
    {
        if (CanPickup())
        {
            rocketMovement.DontAllowMovement();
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
