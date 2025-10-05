using System.Collections.Generic;
using UnityEngine;

public class TraitManager : MonoBehaviour
{
    public List<ITipTrait> TipTraits { get; private set; } = new();
    public TipTraitDependencies TipDependencies;

    public ITipTrait GetRandomTrait()
    {
        return TipTraits.GetRandom();
    }

    private void Awake()
    {
        ITipTrait trait = new DemolitionistTrait();
        trait.Setup(TipDependencies);
        TipTraits.Add(trait);
    }
}
