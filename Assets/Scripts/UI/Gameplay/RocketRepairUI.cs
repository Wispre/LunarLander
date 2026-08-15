using UnityEngine;

public class RocketRepairUI : MonoBehaviour
{
    [SerializeField] private Rocket rocket;

    public void FixRocket()
    {
        rocket.ResetRocket();
    }
}
