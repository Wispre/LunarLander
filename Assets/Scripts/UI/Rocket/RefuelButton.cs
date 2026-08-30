using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RefuelButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float amountPerTick { get; private set; }
    public int costPerTick { get; private set; }

    private Rocket rocket;
    private Coroutine refuelingCO;
    private bool canFuel = false;
    private bool onCooldown;
    private WaitForSeconds delay = new WaitForSeconds(0.5f);

    public void SetupCost(AmountCost cost)
    {
        amountPerTick = cost.Amount;
        costPerTick = cost.Cost;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (refuelingCO != null) return;

        if (rocket.CanFuel(costPerTick) && !onCooldown)
        {
            canFuel = true;
            StartCoroutine(ButtonCooldown());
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
            if(GameStateManager.Instance.currentGameState == GameState.Timer)
            {
                rocket.AddFuel(amountPerTick, 0);

                if (!rocket.CanFuel(0))
                {
                    canFuel = false;
                }
            }
            else
            {
                rocket.AddFuel(amountPerTick, costPerTick);

                if (!rocket.CanFuel(costPerTick))
                {
                    canFuel = false;
                }
            }

            yield return delay;
        }

        refuelingCO = null;
    }

    private IEnumerator ButtonCooldown()
    {
        onCooldown = true;
        yield return delay;
        onCooldown = false;
    }

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }
}
