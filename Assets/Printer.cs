using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Printer : MonoBehaviour//, IPointerDownHandler, IPointerUpHandler
{
/*    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Pointer Down");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Pointer Up");
    }*/

    public void PrintMessage111111111(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            Debug.Log("Pressed test");
        }

        if (ctx.canceled)
        {
            Debug.Log("Released test");
        }
    }
}
