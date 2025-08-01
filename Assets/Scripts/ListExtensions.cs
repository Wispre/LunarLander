using System.Collections.Generic;
using UnityEngine;
public static class ListExtensions
{
    public static T GetRandom<T>(this List<T> thing)
    {
        if (thing == null || thing.Count == 0) return default;

        var index = Random.Range(0, thing.Count);
        return thing[index];
    }
}