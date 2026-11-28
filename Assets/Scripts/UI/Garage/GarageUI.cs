using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GarageUI : MonoBehaviour
{

    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject modSlotParentUI;

    [Header("Prefab")]
    [SerializeField] private SelectableModUI selectablePerkUIPrefab;

    [Header("Mod Info")]
    [SerializeField] private TMP_Text modName;
    [SerializeField] private TMP_Text modDescription;

    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private List<SelectableModUI> selectableModUIs = new();
    private RocketModSO heldMod;
    private SelectableModUI heldSelectableModUI;

    private void Start()
    {
        FillModContainer();
    }

    private void OnEnable()
    {
        SelectableModUI.OnSelectableModUISelected += CancelEquipping;
    }

    private void OnDisable()
    {
        SelectableModUI.OnSelectableModUISelected -= CancelEquipping;
    }

    private void EquipModRequest(EquippedSlotUI ui)
    {
        Debug.Log(heldSelectableModUI.gameObject.name);
        if (this.modManager.Equip(heldMod))
        {
            ui.Equip(heldMod);
            AllowEquipping(false);
            this.heldSelectableModUI.ShowModEquipped();
        }
    }

    private void FillModContainer()
    {
        var modList = modManager.GetModList();

        for (int i = 0; i < modManager.GetModList().Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab);
            prefab.transform.SetParent(modSlotParentUI.transform);
            prefab.Setup(modList[i]);
            selectableModUIs.Add(prefab);

            prefab.OnEquipModRequest += ShowEquipSlotsAvailableVisual;
            prefab.OnUnequipModRequest += RemoveEquipSlotsAvailableVisual;
            prefab.OnCancelEquippingRequest += CancelEquippingVisual;
            prefab.OnSelected += SaveSelectedModUI;
            prefab.OnDeselected += CancelEquipping;
            prefab.OnRequestShowModDestails += ShowModDetails;
            prefab.name = "Selectable " + i;
        }
    }

    private void SaveSelectedModUI(SelectableModUI ui)
    {
        this.heldSelectableModUI = ui;
        Debug.Log(this.heldSelectableModUI.gameObject.name);
    }

    private void AllowEquipping(bool allow)
    {
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.Highlight(allow);
            slot.OnRequestShowModDetails += ShowModDetails;
            slot.OnRequestEquip += EquipModRequest;
        }
    }

    private void OnDestroy()
    {
        foreach(SelectableModUI ui in selectableModUIs)
        {
            ui.OnEquipModRequest -= ShowEquipSlotsAvailableVisual;
            ui.OnUnequipModRequest -= RemoveEquipSlotsAvailableVisual;
            ui.OnCancelEquippingRequest -= CancelEquippingVisual;
            ui.OnSelected -= SaveSelectedModUI;
            ui.OnDeselected -= CancelEquipping;
            ui.OnRequestShowModDestails -= ShowModDetails;
        }

        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.OnRequestShowModDetails -= ShowModDetails;
        }
    }

    private void ShowModDetails(RocketModSO mod)
    {
        this.modName.text = mod.ModName;
        this.modDescription.text = mod.TechnicalDescription;
    }

    private void CancelEquipping(SelectableModUI ui)
    {
        AllowEquipping(false);
    }

    private void ShowEquipSlotsAvailableVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = mod;
        ui.UpdateVisuals(EquipModButtonVisual.Held);
        AllowEquipping(true);
    }

    private void RemoveEquipSlotsAvailableVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = null;
        ui.UpdateVisuals(EquipModButtonVisual.Unequip);
        AllowEquipping(false);
    }

    private void CancelEquippingVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = null;
        ui.UpdateVisuals(EquipModButtonVisual.Equip);
        AllowEquipping(false);
    }
}