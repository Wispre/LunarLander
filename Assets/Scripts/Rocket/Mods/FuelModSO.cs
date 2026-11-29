using UnityEngine;

[CreateAssetMenu(menuName = "Rocket/Mods/Fuel Capacity")]
public class FuelModSO : RocketModSO
{
    [Header("Gameplay")]
    public float Bonus;

    public override void Equip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(Bonus);
    }

    public override void Unequip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(-Bonus);
    }
}
