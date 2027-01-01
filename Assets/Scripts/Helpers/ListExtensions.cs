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

    public static T GetRandomExcluding<T>(this List<T> thing, T toExclude = default)
    {
        if (thing == null || thing.Count == 0) return default;
        if (thing[0].GetType() != toExclude.GetType()) return default;

        if (thing.Contains(toExclude))
        {
            var temp = new List<T>(thing);
            temp.Remove(toExclude);
            var i = Random.Range(0, temp.Count);
            return temp[i];
        }
        else
        {
            var i = Random.Range(0, thing.Count);
            return thing[i];
        } 
    }

    public static T GetRandomObjectAndShorterList<T>(this List<T> thing, out List<T> shorterList, T toExclude = default)
    {
        if (thing == null || thing.Count == 0)
        {
            shorterList = null;
            return default;
        }

        if (thing.Contains(toExclude))
        {
            var temp = new List<T>(thing);
            temp.Remove(toExclude);
            shorterList = temp;

            var i = Random.Range(0, shorterList.Count);
            var collected = shorterList[i];
            shorterList.Remove(collected);
            return collected;
        }
        else
        {
            shorterList = new List<T>(thing);
            var i = Random.Range(0, shorterList.Count);
            var collected = thing[i];
            shorterList.Remove(thing[i]);
            return collected;
        }
    }

    public static T GetFirstInactiveInHierarchy<T>(this List<T> thing) where T : MonoBehaviour
    {
        for(int i = 0; i < thing.Count; i++)
        {
            if (thing[i].gameObject.activeSelf)
            {
                return thing[i];
            }
        }
        return null;
    }
}