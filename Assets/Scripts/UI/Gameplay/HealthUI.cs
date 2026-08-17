using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image fill;

    private Rocket rocket;

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    private void OnEnable()
    {
        rocket.OnHealthAdjusted += UpdateUI;
        fill.fillAmount = rocket.GetHealthLevel();
    }
    private void OnDisable()
    {
        rocket.OnHealthAdjusted -= UpdateUI;
    }

    private void UpdateUI(ValueAdjustment obj)
    {
        fill.fillAmount = obj.change;
    }
}
