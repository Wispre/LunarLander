using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectablePerkUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static GameObject currentSelectablePerk;
    public static Action OnOtherPerkSelected;

    [SerializeField] private EquipModButtonUI equipButtonUI;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private Image backgroundIconSprite;

    private RectTransform targetUI;
    private RocketModSO mod;

    private Action OnEquipMod;
    private Action OnUnequipMod;

    private float x;
    private float y;
    //Check if a button needs an equip or unequip visual change
    public void SubscribeToUpdateVisual(Action<RocketModSO> evt)
    {
        evt += SetupVisual;
    }

    public void UnsubscribeToUpdateVisual(Action<RocketModSO> evt)
    {
        evt -= SetupVisual;
    }

    private void UpdateEquipState()
    {
        equipButtonUI.UpdateVisualAndState(true);
    }
    //

    public void SetupVisual(RocketModSO mod)
    {
        this.mod = mod;
        this.backgroundIconSprite.sprite = mod.Icon;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentSelectablePerk == gameObject)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
            currentSelectablePerk = null;
            return;
        }

        x = targetUI.sizeDelta.x;
        y = targetUI.sizeDelta.y;

        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300);
        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 300);

        EventSystem.current.SetSelectedGameObject(gameObject);
        currentSelectablePerk = gameObject;
        layoutElement.layoutPriority = 2;
        equipButtonUI.gameObject.SetActive(true);
        OnOtherPerkSelected?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData){}

    private void ReturnBack()
    {
        if (currentSelectablePerk != gameObject && x != 0)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        } 
    }

    private void Awake()
    {
        targetUI = GetComponent<RectTransform>();
        equipButtonUI.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        OnOtherPerkSelected += ReturnBack;
    }

    private void OnDisable()
    {
        OnOtherPerkSelected += ReturnBack;

        if(currentSelectablePerk == gameObject)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        }
    }
}
