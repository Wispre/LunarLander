using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TimerModeStartingUI : MonoBehaviour
{
    public event Action<TimerEndReason> OnTimerFinished;

    [SerializeField] private GameObject countdownUI;
    [SerializeField] private TMP_Text countUI;
    [Space]
    [Header("Gameplay Timer")]
    [SerializeField] private GameObject timerPanel;
    [SerializeField] private TMP_Text timerGamePlayTextUI;
    [Header("Results")]
    [SerializeField] private GameObject resultsUI;
    [SerializeField] private GameObject resultsMainPanelUI;
    [SerializeField] private GameStateManager gameStateManager;

    private float timer;

    private Rocket rocket;
    private float maxTime = 60f;

    public void InitiateCountdown()
    {
        StartCoroutine(StartCountdown());
    }

    public void CloseTimerResults()
    {
        Time.timeScale = 1f;
        gameStateManager.SetGameStateWithEvent(GameState.Casual);
        gameObject.SetActive(false);
        rocket.AllowMovement();
    }

    private IEnumerator StartCountdown()
    {
        var timer = 0.5f;
        countdownUI.SetActive(true);

        while(timer > 0f)
        {
            timer -= Time.deltaTime;
            yield return null;

            var newText = timer.ToString("F0");

            if (countUI.text != newText && newText != "0")
            {
                countUI.text = newText;
            }
            else if (newText == "0")
            {
                countUI.text = "GO !!!";
            }
        }

        rocket.AllowMovement();
        countdownUI.SetActive(false);
        timerPanel.SetActive(true);
        timerGamePlayTextUI.text = "5:00";

        StartCoroutine(StartMode());
    }

    private IEnumerator StartMode()
    {
        timer = maxTime;
        resultsUI.SetActive(true);
        while (timer > 0f)
        {
            timer -= Time.deltaTime;

            var setting = MathF.Max(timer, 0);
            var minutes = Mathf.FloorToInt(timer / 60);
            var seconds = Mathf.FloorToInt(timer % 60);
            

            if(timer <= 0f)
            {
                timerGamePlayTextUI.text = "Done !!!";
            }
            else
            {
                timerGamePlayTextUI.text = $"{minutes} : {seconds:00}";
            }
                yield return null;
        }

        resultsMainPanelUI.SetActive(true);
        Time.timeScale = 0f;
        OnTimerFinished?.Invoke(TimerEndReason.Finished);
    }

    private void EarlyEndTimerMode()
    {
        StopAllCoroutines();
        resultsMainPanelUI.SetActive(true);
        OnTimerFinished?.Invoke(TimerEndReason.CanceledEarly);
    }

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    private void OnEnable()
    {
        TimeModeButton.OnTimerModeButtonPressed += EarlyEndTimerMode;
    }

    private void OnDisable()
    {
        TimeModeButton.OnTimerModeButtonPressed -= EarlyEndTimerMode;
    }
}

public enum TimerEndReason
{
    Finished,
    CanceledEarly
}