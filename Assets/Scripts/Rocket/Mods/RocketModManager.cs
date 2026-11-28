using UnityEngine;
using System.Collections.Generic;
using System;

public class RocketModManager : MonoBehaviour
{
    public event Action<RocketModSO> OnModEquipped;
    public event Action<RocketModSO> OnModUnequipped;

    public List<RocketModSO> modsUnequipped { get; set; } = new();
    public List<RocketModSO> modsEquipped { get; set; } = new();

    [SerializeField] private List<RocketModSO> modsInGame = new();

    public List<RocketModSO> GetModList()
    {
        return modsInGame;
    }

    public bool Equip(RocketModSO mod)
    {
        if (modsUnequipped.Contains(mod))
        {
            modsEquipped.Add(mod);
            modsUnequipped.Remove(mod);
            OnModEquipped?.Invoke(mod);
            return true;
        }

        return false;
    }

    public bool Unequip(RocketModSO mod)
    {
        if (modsEquipped.Contains(mod))
        {
            modsUnequipped.Add(mod);
            modsEquipped.Remove(mod);
            OnModUnequipped?.Invoke(mod);
            return true;
        }

        return false;
    }

    private void Awake()
    {
        foreach (RocketModSO mod in modsInGame)
        {
            modsUnequipped.Add(mod);
        }
    }
}
