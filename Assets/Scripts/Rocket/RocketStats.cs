using System;
using UnityEngine;

public class RocketStats : MonoBehaviour
{
    public static RocketStats Instance;

    public event Action OnHealthDepleted;
    public event Action<float> OnLostHealthNormalized;
    public event Action<int> OnHealthRestored;
    [Header("Health")]
    [Min(1)]
    public int StartingHealth = 100;
    public int MaxHealth {  get; private set; }
    public int CurrentHealth { get; private set; }

    public event Action<float> OnRefuelGas;
    public event Action<float> OnGasUsed;
    public event Action OnGasDepleted;
    [Header("Gas")]
    [Min(0)]
    public float RefuelSpeed;
    [Min(50)]
    public float StartingGasCapacity;
    private float gasCapacity;
    private float gas;

    public void LoseHealth(int amount)
    {
        if(CurrentHealth == 0) return;

        amount = Mathf.Abs(amount);

        CurrentHealth -= amount;

        if(CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            OnLostHealthNormalized?.Invoke((float)CurrentHealth / (float)MaxHealth);
            OnHealthDepleted?.Invoke();
        }
        else
        {
            OnLostHealthNormalized?.Invoke((float)CurrentHealth / (float)MaxHealth);
        }
    }

    public void RestoreHealth(int amount)
    {
        if (CurrentHealth == MaxHealth) return;

        amount = Mathf.Abs(amount);

        CurrentHealth += amount;

        if(CurrentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }

        OnHealthRestored?.Invoke(amount);
    }

    public void AddGas(int amount)
    {
        if (gas == gasCapacity) return;

        amount = Mathf.Abs(amount);

        gas += amount;

        if(gas > gasCapacity)
        {
            gas = gasCapacity;
        }

        OnRefuelGas?.Invoke(amount);
    }

    public void DepleteGas(int amount)
    {
        if (gas == 0) return;

        amount = Mathf.Abs(amount);

        gas -= amount;

        if (gas < 0)
        {
            gas = 0;
            OnGasDepleted?.Invoke();
        }
        else
        {
            OnGasUsed?.Invoke(amount);
        }
    }

    private void Awake()
    {
        Instance = this;

        MaxHealth = StartingHealth;
        CurrentHealth = MaxHealth;
        gasCapacity = StartingGasCapacity;
        gas = gasCapacity;
    }
}
