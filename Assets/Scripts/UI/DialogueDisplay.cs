using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueDisplay : MonoBehaviour
{
    public Image PFPSlot;
    public TMP_Text DialogueSlot;
    public GameObject Panel;

    public void ShowDialogue(Sprite PFP, string speaker, string dialogue)
    {
        Panel.SetActive(true);
        PFPSlot.sprite = PFP;
        DialogueSlot.text = $"{speaker}: {dialogue}";
    }
}
