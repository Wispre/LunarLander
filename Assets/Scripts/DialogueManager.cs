using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public Button ContinueButton;
    public Button AcceptButton;
    public Button RejectButton;

    [SerializeField] private GameObject dialogueCanvas;
    [SerializeField] private Image speakerIcon;
    [SerializeField] private TMP_Text dialogueSlot;

    public void EnableUI()
    {
        this.dialogueCanvas.SetActive(true);
    }

    public void DisableUI()
    {
        this.dialogueCanvas.SetActive(false);
    }

    public void DisplayDialogue(DialogueData data)
    {
        this.speakerIcon.sprite = data.SpeakerIcon;
        this.dialogueSlot.text = data.Text;

        this.ContinueButton.gameObject.SetActive(data.ShowContinueButton);
        this.AcceptButton.gameObject.SetActive(data.ShowAcceptButton);
        this.RejectButton.gameObject.SetActive(data.ShowRejectButton);
    }
}

public class DialogueData
{
    public Sprite SpeakerIcon;
    public string Text;
    public bool ShowContinueButton;
    public bool ShowAcceptButton;
    public bool ShowRejectButton;

    public DialogueData(Sprite sprite, string text)
    {
        this.SpeakerIcon = sprite;
        this.Text = text;
    }
}