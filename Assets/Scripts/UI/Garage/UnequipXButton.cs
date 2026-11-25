using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnequipXButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action OnButtonPerformed;

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.IsPointerMoving()) return;

        OnButtonPerformed?.Invoke();
    }
}
