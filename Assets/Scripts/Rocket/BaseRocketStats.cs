using UnityEngine;

[CreateAssetMenu(menuName = "Base Rocket Stats", fileName = "Base Rocket Stats")]
public class BaseRocketStats : ScriptableObject
{
    [Min(10)]
    public int MaxHealh = 10;
    [Min(100)]
    public float GasCapacity = 100;
    [Min(1)]
    public float RefuelSpeed = 1;
}
