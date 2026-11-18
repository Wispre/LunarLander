using TMPro;
using UnityEngine;

public class EquippedSlotUI : MonoBehaviour
{
    public RocketModManager modManager;
    public RocketModSO mod { get; private set; }

    [SerializeField] private TMP_Text perkName;
    [SerializeField] private TMP_Text perkDescription;

    public RocketModSO Equip(RocketModSO mod)
    {
        var previousMod = this.mod;
        this.mod = mod;
        return previousMod;
    }

    public RocketModSO Unequip()
    {
        var previousMod = this.mod;
        this.mod = null;
        return previousMod;
    }
}
