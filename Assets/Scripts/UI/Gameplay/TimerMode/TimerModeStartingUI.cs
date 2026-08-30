using System.Collections;
using TMPro;
using UnityEngine;

public class TimerModeStartingUI : MonoBehaviour
{
    [SerializeField] private GameObject countdownUI;
    [SerializeField] private TMP_Text countUI;

    private Rocket rocket;
    private float maxTime = 5f;

    public void InitiateCountdown()
    {
        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        var timer = maxTime;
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
        gameObject.SetActive(false);
    }
    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }
}
