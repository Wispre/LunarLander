using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private Image speakerImage;
    [SerializeField] private GameObject DialoguePanel;
    [SerializeField] private TMP_Text speakerTextBox;
    [SerializeField] private Rocket rocket;

    public void SetTextAndImage(Image img, string text)
    {
        speakerImage.sprite = img.sprite;
        speakerTextBox.text = text;
    }

    public void SetText(string text)
    {
        speakerTextBox.text = text;
    }

    private void OnEnable()
    {
        rocket.OnRocketTeleportAfterDeath += ShowMadBossDialogue;
    }


    private void OnDisable()
    {
        rocket.OnRocketTeleportAfterDeath -= ShowMadBossDialogue;
    }
    private void ShowMadBossDialogue()
    {
        DialoguePanel.SetActive(true);
        SetText("Boss: Me Mad. Fix ship now!");
    }
}
