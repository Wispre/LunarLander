using UnityEngine;

public class FuelPerk : MonoBehaviour, RocketPerk
{
    [SerializeField] private float bonus;

    public void Equipt(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(bonus);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(-bonus);
    }
}
