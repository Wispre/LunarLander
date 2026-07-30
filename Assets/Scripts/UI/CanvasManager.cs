using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public GameObject MenuOptions;
    public GameObject Garage;
    public GameObject RebindKeyboard;
    public GameObject Settings;
    public GameObject Gameplay;

    private List<GameObject> canvases = new List<GameObject>();

    public void DisableAll()
    {
        foreach(GameObject obj in canvases)
        {
            obj.SetActive(false);
        }
    }
    private void Awake()
    {
        canvases.Add(MenuOptions);
        canvases.Add(Garage);
        canvases.Add(RebindKeyboard);
        canvases.Add(Settings);
        canvases.Add(Gameplay);
    }
}
