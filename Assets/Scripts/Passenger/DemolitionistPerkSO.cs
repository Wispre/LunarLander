using UnityEngine;

[CreateAssetMenu(menuName = "Perks/Demolitionist", fileName = "Demolitionist Perk")]
public class DemolitionistPerkSO : PassengerPerkDataSO
{
    [Header("Data")]
    [Min(0)]
    public int bumpTip = 3;
    [Min(1f)]
    public float minDamage = 4;
}