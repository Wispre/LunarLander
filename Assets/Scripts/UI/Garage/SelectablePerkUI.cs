using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectablePerkUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static GameObject currentSelectablePerk;
    public static Action OnOtherPerkSelected;

    [SerializeField] private GameObject equipButtonUI;
    [SerializeField] private LayoutElement layoutElement;

    private RectTransform targetUI;
    private IRocketPerk perk;

    private float x;
    private float y;

    public void SetupVisual(IRocketPerk perk)
    {
        this.perk = perk;


    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (currentSelectablePerk == gameObject)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.SetActive(false);
            currentSelectablePerk = null;
            return;
        }

        x = targetUI.sizeDelta.x;
        y = targetUI.sizeDelta.y;

        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300);
        targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 300);

        EventSystem.current.SetSelectedGameObject(gameObject);
        currentSelectablePerk = gameObject;
        layoutElement.layoutPriority = 2;
        equipButtonUI.SetActive(true);
        OnOtherPerkSelected?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData){}

    private void ReturnBack()
    {
        if (currentSelectablePerk != gameObject && x != 0)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.SetActive(false);
        } 
    }

    private void Awake()
    {
        targetUI = GetComponent<RectTransform>();
        equipButtonUI.SetActive(false);

        Image img = GetComponent<Image>();

        float num1 = UnityEngine.Random.Range(0f, 1f);
        float num2 = UnityEngine.Random.Range(0f, 1f);
        float num3 = UnityEngine.Random.Range(0f, 1f);

        Color col = new Color(num1, num2, num3);


        img.color = col;
    }

    private void OnEnable()
    {
        OnOtherPerkSelected += ReturnBack;
    }

    private void OnDisable()
    {
        OnOtherPerkSelected += ReturnBack;

        if(currentSelectablePerk == gameObject)
        {
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, x);
            targetUI.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y);
            layoutElement.layoutPriority = 1;
            equipButtonUI.SetActive(false);
        }
    }
}
