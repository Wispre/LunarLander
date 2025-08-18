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

    public static T GetRandomExcluding<T>(this List<T> thing, T toExlude = default)
    {
        if (thing == null || thing.Count == 0) return default;
        if (thing[0].GetType() != toExlude.GetType()) return default;

        if (thing.Contains(toExlude))
        {
            var temp = new List<T>(thing);
            temp.Remove(toExlude);
            var i = Random.Range(0, temp.Count);
            return temp[i];
        }
        else
        {
            var i = Random.Range(0, thing.Count);
            return thing[i];
        }

            
    }
}