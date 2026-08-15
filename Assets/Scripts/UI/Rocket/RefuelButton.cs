using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RefuelButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private float amountPerTick;
    private int costPerTick;

    private Rocket rocket;
    private Coroutine refuelingCO;
    private bool canFuel = false;
    private WaitForSeconds delay = new WaitForSeconds(0.5f);

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    public void SetupCost(FuelAddedData cost)
    {
        amountPerTick = cost.Amount;
        costPerTick = cost.Cost;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (refuelingCO != null) return;

        if (rocket.CanFuel(costPerTick))
        {
            canFuel = true;
            refuelingCO = StartCoroutine(Refuel());
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (refuelingCO == null) return;

        StopCoroutine(refuelingCO);
        refuelingCO = null;
    }

    private IEnumerator Refuel()
    {
        while (canFuel)
        {
            rocket.AddFuel(amountPerTick, costPerTick);

            if (!rocket.CanFuel(costPerTick))
            {
                canFuel = false;
            }
            yield return delay;
        }

        refuelingCO = null;
    }
}
