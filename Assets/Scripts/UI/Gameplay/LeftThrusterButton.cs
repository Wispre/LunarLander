using UnityEngine;
using UnityEngine.EventSystems;

public class LeftThrusterButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private RocketMovement rocket;

    public void OnPointerDown(PointerEventData eventData)
    {
        rocket.GetLeftThrusterInputButton(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rocket.GetLeftThrusterInputButton(false);
    }

    private void Start()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<RocketMovement>();
    }
}
