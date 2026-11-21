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

    private RocketModSO mod;

    private Action OnEquipMod;
    private Action OnUnequipMod;

    public void SetupVisual(RocketModSO mod)
    {
        this.mod = mod;
        this.backgroundIconSprite.sprite = mod.Icon;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentSelectablePerk == gameObject)
        {
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
            currentSelectablePerk = null;
            return;
        }

        EventSystem.current.SetSelectedGameObject(gameObject);
        currentSelectablePerk = gameObject;
        layoutElement.layoutPriority = 2;
        equipButtonUI.gameObject.SetActive(true);
        OnOtherPerkSelected?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData){}

    private void ReturnBack()
    {
        if (currentSelectablePerk != gameObject)
        {
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        }
    }

    private void Awake()
    {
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
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        }
    }
}
