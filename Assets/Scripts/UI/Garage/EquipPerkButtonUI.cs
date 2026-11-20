using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipPerkButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject CornerEImage;
    private bool isEquiped = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateVisual();
    }

    public void OnPointerUp(PointerEventData eventData) { }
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
}
