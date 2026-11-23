using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquippedSlotUI : MonoBehaviour
{
    public RocketModManager modManager;
    public RocketModSO mod { get; private set; }

    [SerializeField] private TMP_Text perkName;
    [SerializeField] private TMP_Text perkDescription;
    [SerializeField] private Image icon;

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

    public void HighlightSlot(bool shouldShighlight)
    {
        if (shouldShighlight)
        {
            this.icon.color = Color.green;
        }
        else
        {
            this.icon.color = Color.white;
        }
    }
}
