using UnityEngine;

public abstract class SpecialLocation : MonoBehaviour
{
    [SerializeField] protected Destination destination;
    [SerializeField] protected AmountCost amountCost;

    private void OnEnable()
    {
        destination.OnlandedLocal += ShowUI;
        destination.OnLeftLocal += HideUI;
    }

    private void OnDisable()
    {
        destination.OnlandedLocal -= ShowUI;
        destination.OnLeftLocal -= HideUI;
    }

    protected virtual void ShowUI(Rocket rocket) { }

    protected virtual void HideUI(Rocket rocket) { }
}
