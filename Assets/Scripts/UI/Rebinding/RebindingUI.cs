using UnityEngine;
using UnityEngine.InputSystem;

public class RebindingUI : MonoBehaviour
{
    public InputActionReference ActionToRebindRef;
    public InputActionAsset InputAsset;
    public Rebind Rebinding;

    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    public void RemapButton()
    {
        ActionToRebindRef.action.Disable();

        rebindingOperation = ActionToRebindRef.action
            .PerformInteractiveRebinding()
            .WithCancelingThrough("<Keyboard>/escape")
            .WithControlsExcluding("Mouse")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => FinishRemapping())
            .OnCancel(operation => FinishRemapping())
            .Start();
    }

    private void FinishRemapping()
    {
        rebindingOperation.Dispose();
        ActionToRebindRef.action.Enable();
        Rebinding.SaveRebinds(InputAsset);
    }
}