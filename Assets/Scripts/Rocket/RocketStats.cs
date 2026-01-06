using System;
using UnityEngine;

public class RocketStats : MonoBehaviour
{
    public static RocketStats Instance;

    public event Action OnHealthDepleted;
    public event Action<float> OnLostHealthNormalized;
    public event Action<int> OnHealthRestored;
    public event Action<float> OnRefuelGas;
    public event Action<float> OnGasUsed;
    public event Action OnGasDepleted;

    [SerializeField] private BaseRocketStats baseStats;

    public int MaxHealth {  get; private set; }
    public int CurrentHealth { get; private set; }
    public float GasCapacity { get; private set; }
    public float Gas { get; private set; }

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
        if (Gas == GasCapacity) return;

        amount = Mathf.Abs(amount);

        Gas += amount;

        if(Gas > GasCapacity)
        {
            Gas = GasCapacity;
        }

        OnRefuelGas?.Invoke(amount);
    }

    public void DepleteGas(int amount)
    {
        if (Gas == 0) return;

        amount = Mathf.Abs(amount);

        Gas -= amount;

        if (Gas < 0)
        {
            Gas = 0;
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

        MaxHealth = baseStats.MaxHealh;
        CurrentHealth = MaxHealth;
        GasCapacity = baseStats.GasCapacity;
        Gas = GasCapacity;
    }
}
