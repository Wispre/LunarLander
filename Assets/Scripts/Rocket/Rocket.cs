using UnityEngine;
using UnityEngine.InputSystem;

public class Rocket : MonoBehaviour
{
    [SerializeField] private RocketMovement movement;
    public Passenger CarriedPassenger { get; private set; }
    public Destination DestinationLandedOn {  get; private set; }

    public void AllowMovement()
    {
        movement.AllowMovement();
    }

    public void DisableMovement()
    {
        movement.DontAllowMovement();
    }

    public void CarryPassenger(Passenger customer)
    {
        this.CarriedPassenger = customer;
    }

    public void AddLandedOnLocation(Destination destination)
    {
        this.DestinationLandedOn = destination;
    }

    public void RemoveLandedOnLocation()
    {
        this.DestinationLandedOn = null;
    }

    public float GetCurrentFuel()
    {
        return movement.Fuel;
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if (DestinationLandedOn == null) return;

            var isCarryingNoOne = CarriedPassenger == null;
            var isSomeoneWaiting = DestinationLandedOn.WaitingPassenger != null;

            if (isCarryingNoOne && isSomeoneWaiting)
            {
                DestinationLandedOn.WaitingPassenger.EnterShip(this);
                DestinationLandedOn.RemoveWaitingPassenger();
            }
        }
    }

    public void DropOffPassenger()
    {
        if (CarriedPassenger == null) return;
        if (CarriedPassenger.Info.ArriveAt != DestinationLandedOn) return;

        CarriedPassenger.gameObject.SetActive(true);
        CarriedPassenger.Arrive(DestinationLandedOn, gameObject.transform.position);
        CarriedPassenger = null;
        DestinationLandedOn.LookForCustomer();
    }
    private void Awake()
    {
        movement = GetComponent<RocketMovement>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
}
