using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipModButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject CornerEImage;
    private bool isEquiped = false;

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.IsPointerMoving())
        {
            return;
        }
        UpdateVisual();
    }
    public void UpdateVisual()
    {
        if (isEquiped)
        {
            isEquiped = false;
            CornerEImage.SetActive(false);
            text.text = "Equip";
        }
        else
        {
            isEquiped = true;
            CornerEImage.SetActive(true);
            text.text = "Unequip";
        }
    }

    public void UpdateVisualAndState(bool state)
    {
        UpdateVisual();
        isEquiped = state;
    }
}
