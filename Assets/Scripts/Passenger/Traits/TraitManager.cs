using System;
using System.Collections.Generic;
using UnityEngine;

public class TraitManager : MonoBehaviour
{
    public Action<Collision2D> OnShipCollided;
    public Action<int> OnShipTookDamage;

    public List<ITipTrait> TipTraits { get; private set; } = new();

    public ITipTrait GetRandomTrait()
    {
        return TipTraits.GetRandom();
    }

    private void Awake()
    {
        ITipTrait trait = new DemolitionistTrait();
        trait.Setup();
        TipTraits.Add(trait);
    }
}
