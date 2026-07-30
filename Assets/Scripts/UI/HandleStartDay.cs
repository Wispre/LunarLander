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
			while (FlightButtonsGroup.alpha < 1f)
			{
				FlightButtonsGroup.alpha += Time.deltaTime * 0.5f;
				yield return null;
			}
		}
		else
		{
			yield return new WaitForSeconds(1);
		}

		rocket.AllowMovement();
		cam.gameObject.SetActive(true);
	}
}