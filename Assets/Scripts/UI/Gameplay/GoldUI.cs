using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textUI;

    private Rocket rocket;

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
        textUI.text = "$" + rocket.Gold.ToString();
    }
}
