using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectableModUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static GameObject CurrentSelectablePerk;
    public static Action OnOtherPerkSelected;

    public GarageUI garageUI;
    [SerializeField] private EquipModButtonUI equipButtonUI;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private Image backgroundIconSprite;

    private RocketModSO mod;
    private bool isEquipped;

    private Action OnEquipMod;
    private Action OnUnequipMod;

    public EquipModButtonState state = EquipModButtonState.Equip;

    public void SetupVisual(RocketModSO mod)
    {
        this.mod = mod;
        this.backgroundIconSprite.sprite = mod.Icon;
    }

    public void UpdateVisuals(bool equipped, RocketModSO mod)
    {
        if(this.mod == mod)
        {
            
        }
    }

    public void ShowEquippingStarted()
    {
        state = EquipModButtonState.Held;
        equipButtonUI.UpdateVisualTo(EquipModButtonState.Held);
    }

    public void ShowEquippingSuccess()
    {
        state = EquipModButtonState.Unequip;
        equipButtonUI.UpdateVisualTo(EquipModButtonState.Unequip);
    }
    public void RemoveHighlight(EquipModButtonState newState)
    {
        state = newState;
        equipButtonUI.UpdateVisualTo(newState);
    }

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.IsPointerMoving()) return;

        if (CurrentSelectablePerk == gameObject)
        {
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
            CurrentSelectablePerk = null;
            garageUI.RemoveHighlight(EquipModButtonState.Equip);
            return;
        }

        EventSystem.current.SetSelectedGameObject(gameObject);
        CurrentSelectablePerk = gameObject;
        layoutElement.layoutPriority = 2;
        equipButtonUI.gameObject.SetActive(true);
        garageUI.ShowModDescription(mod);
        OnOtherPerkSelected?.Invoke();
    }

    private void ReturnBack()
    {
        if (CurrentSelectablePerk != gameObject)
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

    private void Start()
    {
        equipButtonUI.OnButtonPressed += HandleEquipButtonPressed;
    }

    private void OnDestroy()
    {
        if(equipButtonUI != null)
        {
            equipButtonUI.OnButtonPressed -= HandleEquipButtonPressed;
        }
    }

    private void HandleEquipButtonPressed()
    {
        garageUI.HandleEquipButtonPress(mod, this);
    }

    private void OnDisable()
    {
        OnOtherPerkSelected += ReturnBack;

        if(CurrentSelectablePerk == gameObject)
        {
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        }
    }
}
