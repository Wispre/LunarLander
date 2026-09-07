using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TimerModeStartingUI : MonoBehaviour
{
    public event Action OnTimerFinished;
    public event Action OnTimerCanceledEarly;

    [SerializeField] private GameObject countdownUI;
    [SerializeField] private TMP_Text countUI;
    [Space]
    [Header("Gameplay Timer")]
    [SerializeField] private GameObject timerPanel;
    [SerializeField] private TMP_Text timerGamePlayTextUI;
    [Header("Results UI")]
    [SerializeField] private GameObject ResultsUI;

    private float timer;

    private Rocket rocket;
    private float maxTime = 5f;

    public void InitiateCountdown()
    {
        StartCoroutine(StartCountdown());
    }

    public void CloseTimerResults()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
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

        ShowResults();
    }

    private void ShowResults()
    {
        Time.timeScale = 0f;
        ResultsUI.SetActive(true);
    }

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }
}
