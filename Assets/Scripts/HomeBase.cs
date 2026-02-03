using UnityEngine;

public class HomeBase : MonoBehaviour
{
    [SerializeField] private GameObject homeUI;

    private Destination homeDestination;

    private void Start()
    {
        homeDestination = GetComponent<Destination>();

        homeDestination.OnLanded += HomeDestination_OnLanded;
        homeDestination.OnLeft += HomeDestination_OnLeft;
    }

    private void OnDestroy()
    {
        if (homeDestination == null) return;
        homeDestination.OnLanded -= HomeDestination_OnLanded;
        homeDestination.OnLeft -= HomeDestination_OnLeft;
    }

    private void HomeDestination_OnLeft()
    {
        homeUI.SetActive(false);
    }

    private void HomeDestination_OnLanded()
    {
        homeUI.SetActive(true);
    }
}
