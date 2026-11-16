using UnityEngine;

[CreateAssetMenu(menuName = "Rocket/Mods/Thruster Force")]
public class ThrusterModSO : RocketModSO, IRocketPerk
{
    [Header("Gameplay")]
    public float Force;

    public void Equip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(Force);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(-Force);
    }
}
