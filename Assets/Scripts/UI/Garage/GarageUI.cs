using UnityEngine;
using System.Collections.Generic;

public class GarageUI : MonoBehaviour
{
    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject perkSlotParentUI;
    [Header("To Instantiate")]
    [SerializeField] private SelectablePerkUI selectablePerkUIPrefab;
    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private void Start()
    {
        FillPerkContainer();
        SetupEquippedPerkSlots();
    }

    private void UpdateVisuals(RocketModSO modSo)
    {

    }

    private void FillPerkContainer()
    {
        var modList = modManager.GetModList();

        for(int i = 0; i < modManager.GetModList().Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab);
            prefab.transform.SetParent(perkSlotParentUI.transform);
            prefab.SetupVisual(modList[i]);
            
        }
    }

    private void SetupEquippedPerkSlots()
    {//the ones on the equip slot RIGHT SIDE
        var perkCount = modManager.GetModList();

        foreach(EquippedSlotUI slot in equippedSlots)
        {
            slot.modManager = modManager;
        }
    }
}