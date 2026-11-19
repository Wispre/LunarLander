using UnityEngine;

[CreateAssetMenu(menuName = "Rocket/Mods/Thruster Force")]
public class ThrusterModSO : RocketModSO
{
    [Header("Gameplay")]
    public float Force;

    public override void Equip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(Force);
    }

    public override void Unequip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(-Force);
    }
}
