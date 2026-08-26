using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HandleStartDay : MonoBehaviour
{
	public CanvasGroup FlightButtonsGroup;
	public CanvasManager Canvases;
	public Rocket rocket;

    private void Start()
    {
        Canvases.DisableAll();
        StartDay();
    }

    public void StartDay()
	{
		StartCoroutine(EnableControls());
	}

	private IEnumerator EnableControls()
	{
        rocket.AllowMovement();
        Canvases.Gameplay.SetActive(true);

        if (Application.isMobilePlatform)
		{
			FlightButtonsGroup.alpha = 1f;

			while (FlightButtonsGroup.alpha < 1f)
			{
				FlightButtonsGroup.alpha += Time.deltaTime;
				yield return null;
			}
		}
	}
}