public class FuelMod : IRocketPerk
{
    public float Bonus { get; private set; }

    public FuelMod(float bonus)
    {
        this.Bonus = bonus;
    }

    public void Equip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(Bonus);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustFuelCapacity(-Bonus);
    }
}
