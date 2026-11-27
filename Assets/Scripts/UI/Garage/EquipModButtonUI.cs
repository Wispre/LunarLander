using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipModButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action OnButtonPressed;

    public EquipModButtonVisual visual = EquipModButtonVisual.Hide;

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

    private void HandleHideState()
    {
        if(this.visual == EquipModButtonVisual.Held)
        {
            this.visual = EquipModButtonVisual.Equip;
            this.text.text = "Equip";
        }
    }

    public void UpdateVisualTo(EquipModButtonVisual state)
    {
        switch (state)
        {
            case EquipModButtonVisual.Equip:
                this.CornerEImage.SetActive(false);
                this.text.text = "Equip";
                this.visual = state;
                break;

            case EquipModButtonVisual.Held:
                this.text.text = "Equipping";
                this.visual = state;
                break;

            case EquipModButtonVisual.Unequip:
                this.CornerEImage.SetActive(true);
                this.text.text = "Unequip";
                this.visual = state;
                break;

            default:
                HandleHideState();
                break;
        }
    }
}

public enum EquipModButtonVisual
{
    Equip,
    Held,
    Unequip,
    Hide
}
