using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RepairButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private float amountPerTick;
    private int costPerTick;

    private Rocket rocket;
    private Coroutine repairingCO;
    private bool canRepair = false;
    private WaitForSeconds delay = new WaitForSeconds(0.5f);

    public void SetupCost(AmountCost cost)
    {
        amountPerTick = cost.Amount;
        costPerTick = cost.Cost;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (repairingCO != null) return;

        if (rocket.CanRepair(costPerTick))
        {
            canRepair = true;
            repairingCO = StartCoroutine(Repair());
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (repairingCO == null) return;

        StopCoroutine(repairingCO);
        repairingCO = null;
    }

    private IEnumerator Repair()
    {
        while (canRepair)
        {
            rocket.Repair(amountPerTick, costPerTick);

            if (!rocket.CanRepair(costPerTick))
            {
                canRepair = false;
            }

            yield return delay;
        }

        repairingCO = null;
    }

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }
}
