using UnityEngine;
using UnityEngine.EventSystems;

public class RightThrusterButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private RocketMovement rocket;

    public void OnPointerDown(PointerEventData eventData)
    {
        rocket.GetRightThrusterInputButton(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rocket.GetRightThrusterInputButton(false);
    }

    private void Start()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<RocketMovement>();
    }
}
