using UnityEngine;
using UnityEngine.InputSystem;

public class RebindManager : MonoBehaviour
{
    public InputActionAsset InputAsset;
    public Rebind Rebinding;
    private void Start()
    {
        Rebinding.LoadRebinds(InputAsset);
    }
}
