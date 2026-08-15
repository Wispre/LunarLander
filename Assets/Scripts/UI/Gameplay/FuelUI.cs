using UnityEngine;
using UnityEngine.UI;

public class FuelUI : MonoBehaviour
{
    [SerializeField] private Image fill;

    private Rocket rocket;

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    private void OnEnable()
    {
        rocket.OnFuelAdjusted += UpdateUI;
        fill.fillAmount = rocket.GetFuelLevel();
    }
    private void OnDisable()
    {
        rocket.OnFuelAdjusted -= UpdateUI;
    }

    private void UpdateUI(FuelAdjustment obj)
    {
        Debug.Log($"amount {obj.change}");
        fill.fillAmount = obj.change;
    }
}
