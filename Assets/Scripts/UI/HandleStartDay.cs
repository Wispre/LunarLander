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
	public GameObject GameplayCanvas;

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

        PlayerRB.bodyType = RigidbodyType2D.Dynamic;
		Movement.enabled = true;
		PlayerIn.enabled = true;
		GameplayCanvas.SetActive(true);
	}
}