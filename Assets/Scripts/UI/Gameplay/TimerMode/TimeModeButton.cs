using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;

public class TimeModeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static event Action OnTimerModeButtonPressed;

    public LocalizedString StartTimerModeLS;
    public LocalizedString EndTimerModeLS;

    [SerializeField] private TimerModeStartingUI timerModeCanvas;
    [SerializeField] private TMP_Text buttonText;
    private Rocket rocket;

    public void OnPointerDown(PointerEventData eventData)
    {
        if(GameStateManager.Instance.currentGameState == GameState.Casual)
        {
            rocket.DisableMovement();
            GameStateManager.Instance.SetGameStateWithEvent(GameState.Timer);
            timerModeCanvas.gameObject.SetActive(true);
            timerModeCanvas.InitiateCountdown();
        }
        else
        {
            rocket.DisableMovement();
            GameStateManager.Instance.SetGameStateWithEvent(GameState.Casual);
            OnTimerModeButtonPressed?.Invoke();
        }
    }

    public void OnPointerUp(PointerEventData eventData) { }
    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    private void OnEnable()
    {
        UpdateText();
        GameStateManager.Instance.OnGameStateUpdate += UpdateText;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnGameStateUpdate -= UpdateText;
    }

    private void UpdateText()
    {
        if (GameStateManager.Instance.currentGameState == GameState.Timer)
        {
            buttonText.text = EndTimerModeLS.GetLocalizedString();
        }
        else
        {
            buttonText.text = StartTimerModeLS.GetLocalizedString();
        }
    }
}
