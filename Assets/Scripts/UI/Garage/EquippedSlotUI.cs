using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquippedSlotUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public RocketModManager modManager;
    public RocketModSO mod { get; private set; }
    [SerializeField] private Image iconSlot;
    [SerializeField] private GarageUI garageUI;

    private bool isInEquippingMode = false;

    public RocketModSO Equip(RocketModSO mod)
    {
        var previousMod = this.mod;
        this.mod = mod;
        iconSlot.sprite = mod.Icon;
        return previousMod;
    }

    public RocketModSO Unequip()
    {
        var previousMod = this.mod;
        this.mod = null;
        iconSlot.sprite = null;
        return previousMod;
    }

    public void AllowEquippingMod(bool shouldHighlight)
    {
        isInEquippingMode = shouldHighlight;

        if (isInEquippingMode)
        {
            this.iconSlot.color = Color.green;
        }
        else
        {
            this.iconSlot.color = Color.white;
        }
    }

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(mod != null)
        {
            garageUI.ShowModDescription(mod);
        }

        if (isInEquippingMode)
        {
            EquipSelectedMod();
            garageUI.ModGotEquipped();
        }
    }

    private void EquipSelectedMod()
    {
        mod = garageUI.heldMod;
        Equip(mod);
    }
}
