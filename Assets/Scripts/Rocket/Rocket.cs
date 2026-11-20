using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class Rocket : MonoBehaviour
{
    public Passenger CarriedPassenger { get; private set; }
    public Destination DestinationLandedOn {  get; private set; }
    public RocketModManager modManager { get; private set; }
    public float MaxHealth { get; private set; } = 100f;
    public float CurrentHealth { get; private set; }

    public int Gold { get; private set; } = 100;

    public event Action<ValueAdjustment> OnHealthAdjusted;
    public event Action OnRocketDestroyed;
    public event Action OnRocketTeleportAfterDeath;
    public event Action<AmountCost> OnFuelAdded;
    public event Action<ValueAdjustment> OnFuelAdjusted;
    public event Action<int> OnGoldAdjusted;

    [Header("Scripts")]
    [SerializeField] private RocketMovement movement;

    [Header("Particles")]
    [SerializeField] private GameObject explosionAnimation;
    [SerializeField] private ParticleSystem explosionParticleSystem;

    [Header("UI")]
    [SerializeField] private GameObject rocketArt;
    [SerializeField] private RefuelButton RefuelButtonUI;
    [SerializeField] private RepairButton RepairButtonUI;
    [SerializeField] private GameObject TimeModeButtonUI;
    [SerializeField] private GameObject GarageUI;
    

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
            OnHealthAdjusted?.Invoke(new ValueAdjustment(CurrentHealth, MaxHealth));
            DestroyShip();
        }
        else
        {
            OnHealthAdjusted?.Invoke(new ValueAdjustment(CurrentHealth, MaxHealth));
        }
    }
    public void AdjustFuelCapacity(float amount)
    {
        movement.AdjustFuelCapacity(amount);
    }
    public void AdjustThrusterForce(float amount)
    {
        movement.AdjustThrusterForce(amount);
    }

    public void AdjustGold(int amount)
    {
        Gold += amount;

        if(Gold < 0)
        {
            Gold = 0;
        }

        OnGoldAdjusted?.Invoke(amount);
    }

    public void OpenGarage()
    {
        GarageUI.SetActive(true);
    }

    public void CloseGarage()
    {
        GarageUI.SetActive(false);
    }

    public bool CanFuel(float cost)
    {
        if(movement.Fuel < movement.fuelCapacity && Gold >= cost)
        {
            return true;
        }
        return false;
    }

    public bool CanRepair(float cost)
    {
        if(CurrentHealth < MaxHealth && Gold >= cost)
        {
            return true;
        }
        return false;
    }

    public void AddFuel(float fuelAmount, int goldCost)
    {
        if(Gold >= goldCost)
        {
            var cost = goldCost;

            Gold -= goldCost;
            movement.AddFuel(fuelAmount);


            if(Gold < 0)
            {
                goldCost -= Gold;
                Gold = 0;
            }

            OnFuelAdjusted?.Invoke(new ValueAdjustment(movement.Fuel, movement.fuelCapacity));
            OnFuelAdded?.Invoke(new AmountCost(fuelAmount, goldCost));
            OnGoldAdjusted?.Invoke(-cost);
        }
    }

    public void Repair(float repairAmount, int goldCost)
    {
        if (Gold >= goldCost)
        {
            var cost = goldCost;
            Gold -= goldCost;
            CurrentHealth += repairAmount;

            if (CurrentHealth > MaxHealth)
            {
                CurrentHealth = MaxHealth;
            }

            OnHealthAdjusted?.Invoke(new ValueAdjustment(CurrentHealth, MaxHealth));
            OnGoldAdjusted?.Invoke(-cost);
        }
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

    public GameObject GetTimerModeUIButton()
    {
        return TimeModeButtonUI;
    }

    public float GetCurrentFuel()
    {
        return movement.Fuel;
    }

    public float GetFuelLevel()
    {
        return movement.Fuel / movement.fuelCapacity;
    }

    public float GetHealthLevel()
    {
        return CurrentHealth / MaxHealth;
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
        OnHealthAdjusted?.Invoke(new ValueAdjustment(CurrentHealth, MaxHealth));
    }

    public void AllowRefueling(AmountCost price)
    {
        RefuelButtonUI.gameObject.SetActive(true);
        RefuelButtonUI.SetupCost(price);
    }

    public void DisAllowRefueling()
    {
        RefuelButtonUI.gameObject.SetActive(false);
    }

    public void AllowRepairing(AmountCost price)
    {
        RepairButtonUI.gameObject.SetActive(true);
        RepairButtonUI.SetupCost(price);
    }

    public void DisallowRepairing()
    {
        RepairButtonUI.gameObject.SetActive(false);
    }
    private void Awake()
    {
        modManager = gameObject.GetComponent<RocketModManager>();
        CurrentHealth = MaxHealth;
        startingLocation = transform.position;
    }
    private void Start()
    {
        movement = GetComponent<RocketMovement>();
    }

    private void OnEnable()
    {
        movement.OnFuelAdjusted += FireFuelAdjustmentEvent;
        Passenger.OnCompletedArrival += PassengerDelivered;
        GameStateManager.Instance.OnGameStateUpdate += EjectOnTimerModeStart;
        GameStateManager.Instance.OnGameStateUpdate += FreeRepairRefuelInstantly;
        modManager.OnModEquipped += EquipMod;
        modManager.OnModUnequipped += UnequipMod;
    }

    private void OnDisable()
    {
        movement.OnFuelAdjusted -= FireFuelAdjustmentEvent;
        Passenger.OnCompletedArrival -= PassengerDelivered;
        GameStateManager.Instance.OnGameStateUpdate -= EjectOnTimerModeStart;
        GameStateManager.Instance.OnGameStateUpdate -= FreeRepairRefuelInstantly;
        modManager.OnModEquipped -= EquipMod;
        modManager.OnModUnequipped -= UnequipMod;
    }

    private void EquipMod(RocketModSO mod)
    {
        mod.Equip(this);
    }

    private void UnequipMod(RocketModSO mod)
    {
        mod.Unequip(this);
    }

    private void EjectOnTimerModeStart()
    {
        if(CarriedPassenger != null)
        {
            CarriedPassenger.Eject(this.transform.position);
            CarriedPassenger = null;
        }
    }

    private void FreeRepairRefuelInstantly()
    {
        Repair(MaxHealth, 0);
        AddFuel(movement.fuelCapacity, 0);
    }

    private void FireFuelAdjustmentEvent(ValueAdjustment adj)
    {
        OnFuelAdjusted?.Invoke(adj);
    }
    private void PassengerDelivered(Passenger passenger, Destination destination)
    {
        var goldEarned = passenger.GetTotalCompensation();

        Gold += goldEarned;
        OnGoldAdjusted?.Invoke(goldEarned);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var forceHit = collision.relativeVelocity.magnitude;

        if (forceHit >= 2f)
        {
            LoseHealth(forceHit * 5);
        }
    }

    private void DestroyShip()
    {
        shipDestruction = StartCoroutine(StartShipDestruction());
    }

    private IEnumerator StartShipDestruction()
    {
        if (CarriedPassenger != null)
        {
            CarriedPassenger.gameObject.SetActive(true);
            CarriedPassenger.Eject(this.transform.position);
            CarriedPassenger = null;
        }
        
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

        transform.rotation = Quaternion.identity;
        transform.position = startingLocation;
        rocketArt.SetActive(true);
        explosionAnimation.SetActive(false);
        explosionParticleSystem.Stop();
        explosionParticleSystem.gameObject.SetActive(false);

        OnRocketTeleportAfterDeath?.Invoke();
    }
}
