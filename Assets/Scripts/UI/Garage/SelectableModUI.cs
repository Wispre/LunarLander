using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectableModUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static Action<SelectableModUI> OnSelectableModUISelected;

    public event Action<RocketModSO, SelectableModUI> OnEquipModRequest;
    public event Action<RocketModSO, SelectableModUI> OnUnequipModRequest;
    public event Action<RocketModSO, SelectableModUI> OnCancelEquippingRequest;
    public event Action<SelectableModUI> OnSelected;
    public event Action<SelectableModUI> OnDeselected;
    public event Action<RocketModSO> OnRequestShowModDestails;

    public bool isEquipped = false;

    public RocketModSO Mod { get; private set; }

    [Header("UI")]
    [SerializeField] private EquipModButtonUI equipButtonUI;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private Image backgroundIconSprite;

    private bool isSelected = false;
    
    public void Setup(RocketModSO mod)
    {
        this.Mod = mod;
        this.backgroundIconSprite.sprite = mod.Icon;
        this.equipButtonUI.UpdateVisualTo(EquipModButtonVisual.Hide);
    }

    public void ShowModIsEquipped()
    {
        isEquipped = true;
        UpdateVisuals(EquipModButtonVisual.Unequip);
    }

    public void ShowModIsUnEquipped()
    {
        isEquipped = false;
        UpdateVisuals(EquipModButtonVisual.Equip);
    }

    public void UpdateVisuals(EquipModButtonVisual state)
    {
        switch (state)
        {
            case EquipModButtonVisual.Equip:
                ShowAbleToEquip();
                break;

            case EquipModButtonVisual.Held:
                ShowEquippingStarted();
                break;

            case EquipModButtonVisual.Unequip:
                ShowAbleToUnequip();
                break;
            case EquipModButtonVisual.Hide:
                HideEquipButton();
                break;

            default:
                break;
        }
    }

    public void OnPointerDown(PointerEventData eventData) { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.IsPointerMoving()) return;

        if (isSelected)
        {
            DeselectUI();
        }
        else
        {
            SelectUI();
        }

        if(Mod != null)
        {
            OnRequestShowModDestails?.Invoke(Mod);
        }
    }

    public void DeselectUI()
    {
        UpdateVisuals(EquipModButtonVisual.Hide);
        isSelected = false;
        layoutElement.layoutPriority = 1;
        OnDeselected?.Invoke(this);
        Debug.Log("Deselected");
    }

    private void SelectUI()
    {
        OnSelected?.Invoke(this);

        if (isEquipped)
        {
            UpdateVisuals(EquipModButtonVisual.Unequip);
        }
        else
        {
            UpdateVisuals(EquipModButtonVisual.Equip);
        }

        isSelected = true;
        layoutElement.layoutPriority = 2;
        OnSelectableModUISelected?.Invoke(this);
    }

    private void ReturnBackIfNotSelected(SelectableModUI ui)
    {
        if (ui != this)
        {
            layoutElement.layoutPriority = 1;
            isSelected = false;
            equipButtonUI.gameObject.SetActive(false);
            UpdateVisuals(EquipModButtonVisual.Hide);
        }
    }

    public void ShowAbleToEquip()
    {
        equipButtonUI.UpdateVisualTo(EquipModButtonVisual.Equip);
        equipButtonUI.gameObject.SetActive(true);
        isEquipped = false;
    }

    public void ShowEquippingStarted()
    {
        equipButtonUI.UpdateVisualTo(EquipModButtonVisual.Held);
    }

    public void ShowAbleToUnequip()
    {
        equipButtonUI.UpdateVisualTo(EquipModButtonVisual.Unequip);
        equipButtonUI.gameObject.SetActive(true);
        isEquipped = true;
    }

    public void HideEquipButton()
    {
        equipButtonUI.UpdateVisualTo(EquipModButtonVisual.Hide);
        equipButtonUI.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        OnSelectableModUISelected += ReturnBackIfNotSelected;
        equipButtonUI.OnButtonPressed += EquipModButtonPressed;
    }

    private void OnDisable()
    {
        OnSelectableModUISelected -= ReturnBackIfNotSelected;
        equipButtonUI.OnButtonPressed -= EquipModButtonPressed;
    }

    private void EquipModButtonPressed()
    {
        if(equipButtonUI.visual == EquipModButtonVisual.Equip)
        {
            OnEquipModRequest?.Invoke(Mod, this);
        }
        else if(equipButtonUI.visual == EquipModButtonVisual.Held)
        {
            OnCancelEquippingRequest?.Invoke(Mod, this);
        }
        else if (equipButtonUI.visual == EquipModButtonVisual.Unequip)
        {
            OnUnequipModRequest?.Invoke(Mod, this);
        }
    }
}
