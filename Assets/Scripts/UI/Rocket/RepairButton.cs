using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RepairButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float amountPerTick { get; private set; }
    public int costPerTick { get; private set; }

    private Rocket rocket;
    private Coroutine repairingCO;
    private bool canRepair = false;
    private bool onCooldown;
    private WaitForSeconds delay = new WaitForSeconds(0.5f);

    public void SetupCost(AmountCost cost)
    {
        amountPerTick = cost.Amount;
        costPerTick = cost.Cost;
    }
    public AmountCost GetCost()
    {
        return new AmountCost(amountPerTick, costPerTick);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (repairingCO != null) return;

        if (rocket.CanRepair(costPerTick) && !onCooldown)
        {
            canRepair = true;
            StartCoroutine(ButtonCooldown());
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
            if(GameStateManager.Instance.currentGameState == GameState.Timer)
            {
                rocket.Repair(amountPerTick, 0);
                if (!rocket.CanRepair(0))
                {
                    canRepair = false;
                }
            }
            else
            {
                rocket.Repair(amountPerTick, costPerTick);
                if (!rocket.CanRepair(costPerTick))
                {
                    canRepair = false;
                }
            }

            yield return delay;
        }

        repairingCO = null;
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
