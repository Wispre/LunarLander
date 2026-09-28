using UnityEngine;

[RequireComponent(typeof(Destination))]
public abstract class SpecialLocation : MonoBehaviour
{
    [SerializeField] protected AmountCost amountCost;

    protected Destination destination;

    private void Awake()
    {
        destination = GetComponent<Destination>();
    }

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
