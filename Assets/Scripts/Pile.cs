using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class Pile : MonoBehaviour
{
    private List<Item> pile;
    private int previousValue;
    private int previousSuit; // store suit/color of previous card

    [SerializeField] private Image topCardImage; // UI image to show last played card

    private void Awake()
    {
        pile = new();
        if (topCardImage != null)
            topCardImage.gameObject.SetActive(false);
    }

    public void NewPile()
    {
        if (pile == null)
            pile = new List<Item>();

        pile.Clear();
        previousValue = 0;
        previousSuit = 0;

        if (topCardImage != null)
            topCardImage.gameObject.SetActive(false);
    }

    public int GetPileCount()
    {
        if (pile == null) return 0;
        return pile.Count;
    }

    public List<Item> GetTopCard()
    {
        return pile;
    }

    public Sprite GetLastcardSprite()
    {
        var last = GetLastCard();
        return last != null ? last.icon : null;
    }

    private int GetLastCardValue()
    {
        var last = GetLastCard();
        return last != null ? last.value : 0;
    }

    private Item GetLastCard()
    {
        if (pile == null || pile.Count == 0) return null;
        return pile[pile.Count - 1];
    }

    public void SetPreviousValue(int value) => previousValue = value;

    public void AddCardWithTop(Item item)
    {
        pile.Add(item);
        UpdatePreviousFromItem(item);
    }

    public void NewCardsOnTop(List<Item> items)
    {
        if (pile.Count > 0)
        {
            previousValue = pile[0].value;

        }

        pile.Clear();
        if (items == null) return;
        pile = new List<Item>(items);

        Item last = GetLastCard();

        if (last != null)
            UpdatePreviousFromItem(last);
        else
        {
            previousValue = 0;
            previousSuit = 0;
            if (topCardImage != null)
                topCardImage.gameObject.SetActive(false);
        }
    }

    private void UpdatePreviousFromItem(Item item)
    {
        if (item == null)
        {
            previousValue = 0;
            previousSuit = 0;
            if (topCardImage != null)
                topCardImage.gameObject.SetActive(false);
            return;
        }

        if (topCardImage != null)
        {
            topCardImage.sprite = item.icon;
            topCardImage.gameObject.SetActive(true);
        }
    }

    // expose previous value and suit for other systems (read-only)
    public int PreviousSuit => previousSuit;
    public int PreviousValue => previousValue;

    public int GetMinValueToPlay(out bool CanOnlyPlayThisOne, out int NumberOfCardNeeded)
    {
        if (pile == null || pile.Count == 0)
        {
            CanOnlyPlayThisOne = false;
            NumberOfCardNeeded = 0;
            return 0;
        }
        CanOnlyPlayThisOne = (previousValue == GetLastCardValue());
        NumberOfCardNeeded = pile.Count;
        return GetLastCardValue();
    }
}
