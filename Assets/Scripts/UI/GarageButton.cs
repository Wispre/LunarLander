using UnityEngine;
using UnityEngine.EventSystems;

public class GarageButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private GameObject garagePanelUI;

    public void OnPointerDown(PointerEventData eventData)
    {
        garagePanelUI.gameObject.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData){}
}
