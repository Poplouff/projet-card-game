using UnityEngine;
using UnityEngine.UI;

public class ItemSlotView : MonoBehaviour
{
    [SerializeField] RectTransform card;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;
    [SerializeField] private Sprite emptySprite;

    public void SetIcon(Sprite icon)
    {
        iconImage.sprite = icon;
        iconImage.enabled = icon != null;
    }

    public void SetOnClick(System.Action callback)
    {
        button.onClick.RemoveAllListeners();
        if (callback != null)
            button.onClick.AddListener(() => callback());
    }

    public void Clear()
    {
        iconImage.sprite = emptySprite;
        button.onClick.RemoveAllListeners();
    }
    public void Select()
    {
        card.anchoredPosition += new Vector2(0, 2);
        card.sizeDelta += new Vector2(2, 2);
    }
    public void UnSelect()
    {
        card.anchoredPosition -= new Vector2(0, 2);
        card.sizeDelta -= new Vector2(2, 2);
    }

    public void YourTurn()
    {
        card.sizeDelta += new Vector2(2, 5);
    }

    public void NotYourTurn()
    {
        card.sizeDelta -= new Vector2(2, 5);
    }

    public void CanBePlayed()
    {
    }
}
