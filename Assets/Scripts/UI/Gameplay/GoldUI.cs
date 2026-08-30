using System.Collections;
using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textUI;
    [SerializeField] private TMP_Text goldGainLostUI;

    private Rocket rocket;
    private bool isFading;

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    private void OnEnable()
    {
        rocket.OnGoldAdjusted += UpdateUI;
    }

    private void OnDisable()
    {
        rocket.OnGoldAdjusted -= UpdateUI;
    }

    private void UpdateUI(int cost)
    {
        if (cost == 0) return;

        textUI.text = "$" + rocket.Gold.ToString();

        if (!isFading)
        {
            StartCoroutine(FadeAmount(cost));
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(FadeAmount(cost));
        }
    }

    private IEnumerator FadeAmount(int amountAdjusted)
    {
        isFading = true;
        goldGainLostUI.alpha = 1f;

        if(amountAdjusted > 0)
        {
            goldGainLostUI.text = $"${Mathf.Abs(amountAdjusted)}";
        }
        else if(amountAdjusted < 0)
        {
            goldGainLostUI.text = $"-${Mathf.Abs(amountAdjusted)}";
        }


            while (goldGainLostUI.alpha > 0f)
            {
                goldGainLostUI.alpha -= Time.deltaTime;
                yield return null;
            }

        isFading = false;
    }
}
