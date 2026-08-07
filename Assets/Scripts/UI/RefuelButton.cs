using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class RefuelButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Rocket rocket;
    private Coroutine refuelingCO;

    private void Awake()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (refuelingCO != null) return;

        refuelingCO = StartCoroutine(Refuel());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (refuelingCO != null) return;

        StopCoroutine(refuelingCO);
    }

    private IEnumerator Refuel()
    {
        while (true)
        {
            Debug.Log("print");
            yield return null;
            refuelingCO = null;
        }
    }
}
