using UnityEngine;
using UnityEngine.InputSystem;

public class Rebind : MonoBehaviour
{
    private const string REBIND_KEY = "rebinds";
    public void SaveRebinds(InputActionAsset inputAsset)
    {
        var rebinds = inputAsset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(REBIND_KEY, rebinds);
    }

    public void LoadRebinds(InputActionAsset inputAsset)
    {
        if (PlayerPrefs.HasKey(REBIND_KEY))
        {
            var rebinds = PlayerPrefs.GetString(REBIND_KEY);
            inputAsset.LoadBindingOverridesFromJson(rebinds);
        }
    }
}