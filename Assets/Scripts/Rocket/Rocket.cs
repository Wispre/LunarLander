using System;
using System.Collections;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [Header("Scripts")]
    [SerializeField] private RocketMovement movement;

    [Header("Particles")]
    [SerializeField] private GameObject explosionAnimation;
    [SerializeField] private ParticleSystem explosionParticleSystem;

    [Header("UI")]
    [SerializeField] private GameObject rocketArt;
    [SerializeField] private GameObject RefuelButtonUI;
    [SerializeField] private GameObject RepairButtonUI;
    
    public Passenger CarriedPassenger { get; private set; }
    public Destination DestinationLandedOn {  get; private set; }
    public float MaxHealth { get; private set; } = 100f;
    public float CurrentHealth { get; private set; }

    public int Gold { get; private set; }

    public event Action<float> OnRocketTakeDamage;
    public event Action OnRocketDestroyed;
    public event Action OnRocketTeleportAfterDeath;

    private Coroutine shipDestruction;
    private WaitForSeconds explosionDelay = new WaitForSeconds(5f);
    private Vector3 startingLocation;

    public void LoseHealth(float amount)
    {
        if (CurrentHealth <= 0) return;

        CurrentHealth -= amount;

        if(CurrentHealth <= 0)
        {
            CurrentHealth = 0f;
            OnRocketTakeDamage?.Invoke(amount);
            DestroyShip();
        }
        else
        {
            OnRocketTakeDamage?.Invoke(amount);
        }
    }

    public void AddFuel(float fuelAmount, int goldCost)
    {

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

    public void Pickup()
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

    public void DropOffPassenger()
    {
        if (CarriedPassenger == null) return;
        if (CarriedPassenger.Info.ArriveAt != DestinationLandedOn) return;

        CarriedPassenger.gameObject.SetActive(true);
        CarriedPassenger.Arrive(DestinationLandedOn, gameObject.transform.position);
        CarriedPassenger = null;
        DestinationLandedOn.LookForCustomer();
    }

    public void ResetRocket()
    {
        CurrentHealth = MaxHealth;
        movement.AllowMovement();
    }

    public void AllowRefueling()
    {

    }

    public void AllowRepairing()
    {

    }
    private void Awake()
    {
        CurrentHealth = MaxHealth;
        startingLocation = transform.position;
    }
    private void Start()
    {
        movement = GetComponent<RocketMovement>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var forceHit = collision.relativeVelocity.magnitude;

        if (forceHit >= 2f)
        {
            LoseHealth(forceHit * 20);
        }
    }

    private void DestroyShip()
    {
        shipDestruction = StartCoroutine(StartShipDestruction());
    }

    private IEnumerator StartShipDestruction()
    {
        ShowShipBeingDestroyed();
        yield return explosionDelay;
        RespawnDestroyedShip();
    }

    private void ShowShipBeingDestroyed()
    {
        movement.DontAllowMovement();
        rocketArt.SetActive(false);
        explosionAnimation.SetActive(true);
        explosionParticleSystem.gameObject.SetActive(true);
        explosionParticleSystem.Play();
    }

    private void RespawnDestroyedShip()
    {
        OnRocketDestroyed?.Invoke();

        transform.position = startingLocation;
        transform.rotation = Quaternion.identity;
        rocketArt.SetActive(true);
        explosionAnimation.SetActive(false);
        explosionParticleSystem.Stop();
        explosionParticleSystem.gameObject.SetActive(false);

        OnRocketTeleportAfterDeath?.Invoke();
    }
}
