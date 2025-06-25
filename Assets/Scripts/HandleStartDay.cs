using System.Collections;
using UnityEngine;

public class HandleStartDay : MonoBehaviour
{
	public CanvasGroup FlightButtonsGroup;

	public void StartDay()
	{
		StartCoroutine(EnableControls());
	}

	private IEnumerator EnableControls()
	{
		while(FlightButtonsGroup.alpha < 1f)
		{
			FlightButtonsGroup.alpha += Time.deltaTime * 0.5f;
			yield return null;
		}
	}
}