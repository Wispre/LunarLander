using UnityEngine;

[CreateAssetMenu(menuName = "Rocket/Mods/Fuel Capacity")]
public class FuelModSO : RocketModSO, IRocketPerk
{
    [Header("Gameplay")]
    public float Bonus;

    public void Equip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(Bonus);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(-Bonus);
    }
}
