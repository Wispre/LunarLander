using UnityEngine;
using UnityEngine.EventSystems;

public class TimeModeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private TimerModeStartingUI timerModeCanvas;
    private Rocket rocket;

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        rocket.DisableMovement();
        GameStateManager.Instance.SetGameStateWithEvent(GameState.Timer);
        timerModeCanvas.gameObject.SetActive(true);
        timerModeCanvas.InitiateCountdown();
        gameObject.SetActive(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
    }
}
