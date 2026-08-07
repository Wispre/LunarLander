using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HandleStartDay : MonoBehaviour
{
	public CanvasGroup FlightButtonsGroup;
	public CanvasManager Canvases;
	public CinemachineCamera cam;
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
		if (Application.isMobilePlatform)
		{
            //cam.gameObject.SetActive(true);
			while (FlightButtonsGroup.alpha < 1f)
			{
				FlightButtonsGroup.alpha += Time.deltaTime * 0.5f;
				yield return null;
			}
        }
		else
		{
            //cam.gameObject.SetActive(true);
			//yield return new WaitForSeconds(1);
        }

		rocket.AllowMovement();
		Canvases.Gameplay.SetActive(true);
	}
}