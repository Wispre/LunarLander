using UnityEngine;
using UnityEngine.InputSystem;

public class Rocket : MonoBehaviour
{
    [SerializeField] private RocketMovement movement;
    public bool IsControllable = true;
    public Passenger CarriedPassenger { get; private set; }
    public Destination DestinationLandedOn {  get; private set; }

    private void Awake()
    {
        movement = GetComponent<RocketMovement>();
    }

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
        CarriedPassenger = customer;
    }

    public void Pickup(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if(CarriedPassenger == null && DestinationLandedOn.WaitingPassenger != null)
            {
                DisableMovement();
                DestinationLandedOn.WaitingPassenger.EnterShip(this);
            }
        }
    }
}
