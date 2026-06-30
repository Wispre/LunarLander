using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HandleStartDay : MonoBehaviour
{
	public CanvasGroup FlightButtonsGroup;
	public GameObject MenuCanvas;
	public CinemachineCamera cam;
	public Rocket rocket;

    private void Awake()
    {
        MenuCanvas.SetActive(true);
    }

    private void Start()
    {
		StartDay();
		cam.Priority = 10;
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