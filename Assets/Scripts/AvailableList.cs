using System.Collections.Generic;
using UnityEngine;

public class AvailableList
{
    public List<GameObject> InUse { get; private set; } = new();
    public List<GameObject> Available { get; private set; } = new();

    private GameObject container;

    public AvailableList(GameObject container)
    {
        this.container = container;
    }

    public void AddToPool(GameObject obj)
    {
        obj.transform.parent = obj.transform;
    }

    public bool Use(GameObject obj)
    {
        if (Available.Contains(obj))
        {
            Available.Remove(obj);
            InUse.Add(obj);
            return true;
        }

        return false;
    }

    public bool FreeUp(GameObject obj)
    {
        if (InUse.Contains(obj))
        {
            Available.Add(obj);
            InUse.Remove(obj);
            obj.SetActive(false);
            return true;
        }

        return false;
    }
}
