using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [Header("Canvases")]
    public GameObject MenuOptions;
    public GameObject Garage;
    public GameObject RebindKeyboard;
    public GameObject Settings;
    public GameObject Gameplay;
    public GameObject RocketRepair;

    [Header("Other")]
    [SerializeField] private Rocket rocket;

    private List<GameObject> canvases = new List<GameObject>();

    private void OnEnable()
    {
        rocket.OnRocketTeleportAfterDeath += ShowRocketRepairUI;
    }

    private void OnDisable()
    {
        rocket.OnRocketTeleportAfterDeath -= ShowRocketRepairUI;
    }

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

    private void ShowRocketRepairUI()
    {
        RocketRepair.SetActive(true);
    }
}
