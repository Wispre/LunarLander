using System.Collections.Generic;
using UnityEngine;
public static class ListExtensions
{
    public static T GetRandom<T>(this List<T> thing)
    {
        var index = Random.Range(0, thing.Count);
        return thing[index];
    }
}
