using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipModButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action OnButtonPressed;

    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject CornerEImage;

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.IsPointerMoving())
        {
            return;
        }

        OnButtonPressed?.Invoke();
    }

    public void UpdateVisualTo(EquipModButtonState state)
    {
        if (state == EquipModButtonState.Equip)
        {
            CornerEImage.SetActive(false);
            text.text = "Equip";
        }
        else if(state == EquipModButtonState.Held)
        {
            text.text = "Equipping";
        }
        else if(state == EquipModButtonState.Unequip)
        {
            CornerEImage.SetActive(true);
            text.text = "Unequip";
        }
    }
}

public enum EquipModButtonState
{
    Equip,
    Held,
    Unequip
}
