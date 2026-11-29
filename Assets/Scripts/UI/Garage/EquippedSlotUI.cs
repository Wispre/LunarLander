using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;

public class EquippedSlotUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action<EquippedSlotUI> OnRequestEquip;
    public event Action<EquippedSlotUI> OnRequestUnequip;
    public event Action<RocketModSO> OnRequestShowModDetails;

    public RocketModSO mod { get; private set; }
    [SerializeField] private Image iconSlot;
    [SerializeField] private BasicButton unequipButton;

    private bool isInEquippingMode = false;

    public void Highlight(bool shouldHighlight)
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

    public void Equip(RocketModSO mod)
    {
        this.mod = mod;
        this.iconSlot.sprite = mod.Icon;
        this.unequipButton.gameObject.SetActive(true);
    }

    public void Unequip(RocketModSO mod)
    {
        this.mod = null;
        this.iconSlot.sprite = null;
        this.unequipButton.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isInEquippingMode)
        {
            OnRequestEquip?.Invoke(this);
        }

        if(mod != null)
        {
            OnRequestShowModDetails?.Invoke(mod);
        }
    }

    private void OnEnable()
    {
        unequipButton.OnButtonPerformed += RequestUnequip;
    }

    private void OnDisable()
    {
        unequipButton.OnButtonPerformed -= RequestUnequip;
    }

    private void RequestUnequip()
    {
        OnRequestUnequip?.Invoke(this);
    }
}
