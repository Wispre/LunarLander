using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;

public class EquippedSlotUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action<EquippedSlotUI> OnRequestEquip;
    public event Action<RocketModSO> OnRequestUnequip;
    public event Action<RocketModSO> OnRequestShowModDetails;

    public RocketModSO mod { get; private set; }
    [SerializeField] private Image iconSlot;
    [SerializeField] private BasicButton UnequipButton;

    private bool isInEquippingMode = false;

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
        if (isInEquippingMode)
        {
            UnequipButton.gameObject.SetActive(true);
            OnRequestEquip?.Invoke(this);
        }

        if(mod != null)
        {
            OnRequestShowModDetails?.Invoke(mod);
        }
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
}
