using TMPro;
using UnityEngine;

public class FuelUI : MonoBehaviour
{
    public TMP_Text text;

    private Refuel fuel;

    private void Awake()
    {
        fuel = GetComponent<Refuel>();
    }

    private void Update()
    {
        text.text = fuel.Gas.ToString("F0") + "%";
    }
}
