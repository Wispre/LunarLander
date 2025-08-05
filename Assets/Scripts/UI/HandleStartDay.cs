using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandleStartDay : MonoBehaviour
{
	public CanvasGroup FlightButtonsGroup;
	public Rigidbody2D PlayerRB;
	public RocketMovement Movement;
	public PlayerInput PlayerIn;
	public GameTimer timer;
	public GameObject MenuCanvas;

    private void Awake()
    {
        MenuCanvas.SetActive(true);
    }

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

		PlayerRB.bodyType = RigidbodyType2D.Dynamic;
		Movement.enabled = true;
		PlayerIn.enabled = true;
		//timer.StartTimer();
	}
}