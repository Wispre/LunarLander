using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image HealthBarFillImage;

    private void RocketStats_OnLostHealth(float amount)
    {
        HealthBarFillImage.fillAmount = amount;
    }
}
