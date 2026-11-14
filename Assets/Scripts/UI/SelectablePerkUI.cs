using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectablePerkUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static GameObject currentSelectablePerk;
    public static Action OnOtherPerkSelected;

    private RectTransform targetUI;

    private float x;
    private float y;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentSelectablePerk == gameObject)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            currentSelectablePerk = null;
            return;
        }

        x = targetUI.sizeDelta.x;
        y = targetUI.sizeDelta.y;

        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300);
        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 300);

        EventSystem.current.SetSelectedGameObject(gameObject);
        currentSelectablePerk = gameObject;
        OnOtherPerkSelected?.Invoke();

        Debug.Log(x);
    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    private void ReturnBack()
    {
        if (currentSelectablePerk != gameObject && x != 0)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
        } 
    }

    private void Awake()
    {
        targetUI = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        OnOtherPerkSelected += ReturnBack;
    }

    private void OnDisable()
    {
        OnOtherPerkSelected += ReturnBack;
    }
}
