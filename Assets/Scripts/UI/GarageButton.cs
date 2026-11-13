using UnityEngine;
using UnityEngine.EventSystems;

public class GarageButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private GameObject garageUI;

    public void OnPointerDown(PointerEventData eventData)
    {
        garageUI.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData){}
}
