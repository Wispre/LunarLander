using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectableModUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static SelectableModUI CurrentSelectableMod;
    public static Action OnOtherPerkSelected;

    public GarageUI garageUI;
    [SerializeField] private EquipModButtonUI equipButtonUI;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private Image backgroundIconSprite;

    public RocketModSO Mod {  get; private set; }

    public EquipModButtonState state = EquipModButtonState.Equip;

    public void SetupVisual(RocketModSO mod)
    {
        this.Mod = mod;
        this.backgroundIconSprite.sprite = mod.Icon;
    }

    public void UpdateVisuals(bool equipped, RocketModSO mod)
    {
        if(this.Mod == mod)
        {
            if (!equipped)
            {
                ShowAbleToEquip();
            }
        }
    }

    public void ShowAbleToEquip()
    {
        state = EquipModButtonState.Equip;
        equipButtonUI.UpdateVisualTo(EquipModButtonState.Equip);
    }

    public void ShowEquippingStarted()
    {
        state = EquipModButtonState.Held;
        equipButtonUI.UpdateVisualTo(EquipModButtonState.Held);
    }

    public void ShowUnequip()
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

        if (CurrentSelectableMod == this)
        {
            PointerUpDeselectUI();
            return;
        }

        PointerUpSelectUI();

        if(CurrentSelectableMod != this)
        {
            ShowAbleToEquip();
            garageUI.RemoveHighlight(EquipModButtonState.Equip);
        }
    }

    private void PointerUpDeselectUI()
    {
        layoutElement.layoutPriority = 1;
        equipButtonUI.gameObject.SetActive(false);
        CurrentSelectableMod = null;
        garageUI.RemoveHighlight(EquipModButtonState.Equip);
    }

    private void PointerUpSelectUI()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
        CurrentSelectableMod = this;
        layoutElement.layoutPriority = 2;
        equipButtonUI.gameObject.SetActive(true);
        garageUI.ShowModDescription(Mod);
        OnOtherPerkSelected?.Invoke();
    }

    private void ReturnBack()
    {
        if (CurrentSelectableMod != gameObject)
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
        OnOtherPerkSelected -= ReturnBack;

        if (CurrentSelectableMod == gameObject)
        {
            layoutElement.layoutPriority = 1;
            equipButtonUI.gameObject.SetActive(false);
        }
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
        garageUI.HandleEquipButtonPress(Mod, this);
    }
}
