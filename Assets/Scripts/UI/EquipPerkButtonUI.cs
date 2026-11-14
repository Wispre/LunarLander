using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipPerkButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TMP_Text text;
    private bool isEquiped = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isEquiped)
        {
            isEquiped = false;
            text.text = "Equip";
        }
        else
        {
            isEquiped = true;
            text.text = "Unequip";
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
    }
}
