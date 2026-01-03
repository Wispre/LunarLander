using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image HealthBarFillImage;

    private void Start()
    {
        RocketStats.Instance.OnLostHealthNormalized += RocketStats_OnLostHealth;
    }

    private void OnDestroy()
    {
        RocketStats.Instance.OnLostHealthNormalized -= RocketStats_OnLostHealth;
    }

    private void RocketStats_OnLostHealth(float amount)
    {
        HealthBarFillImage.fillAmount = amount;
    }
}
