using UnityEngine;
using System.Collections.Generic;
public class Inventory
{

    [SerializeField] private List<InventorySlot> slots;

    public Inventory()
    {
        slots = new List<InventorySlot>();
    }

    public List<InventorySlot> GetSlots()
    {
        return slots;
    }

    public bool AddSlot(out InventorySlot slot)
    {
        slots.Add(new InventorySlot());

        slot = slots[slots.Count - 1];
        return true;
    }

    public bool removeSlot(int slotNumber)
    {
        if (slots.Count == 0 || slots[slotNumber].item != null)
        {
            return false;
        }
        slots.Remove(slots[slotNumber]);
        return true;
    }

    public int GetIndex(Item item)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
                return i;
        }
        return -1;
    }

    public void RemoveCard(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;
        // clear and remove the slot to keep slots list consistent
        slots[slotIndex].Clear();
        // remove the empty slot from the list
        slots.RemoveAt(slotIndex);
    }
    
    public void RemoveCard(Item Card)
    {
        // find the index of the card and remove it properly
        int index = GetIndex(Card);
        if (index < 0)
        {
            Debug.Log("Attempted to remove a card that is not in inventory");
            return;
        }
        RemoveCard(index);
    }

    public bool AddItem(Item item, int amount = 1)
    {
        InventorySlot slot;

        AddSlot(out slot);

        slot.SetItem(item, amount);
        return true;
    }
    public int GetOccupiedSlotCount()
    {
        int count = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            if (!slots[i].IsEmpty)
                count++;
        }
        return count;
    }
    public bool IsInInventory(Item item)
    {
        return GetIndex(item) != -1;
    }

    public void Clear()
    {
        
        slots.Clear();
    }

    public List<Item> GetAllItem()
    {
        List<Item> list = new List<Item>();
        foreach(InventorySlot slot in slots)
        {
            if (slot != null && slot.item != null)
                list.Add(slot.item);
        }
        return list;
    }

    public List<Item> GetAllPlayableCards(Pile pile)
    {
        List<Item> allCardsInHands = GetAllItem();
        List<Item> allValidCards = new List<Item>();

        int minValue = pile.GetMinValueToPlay(out bool canOnlyPlayThatCard, out int numberOfCardNeeded);

        foreach(Item card in allCardsInHands)
        {
            bool valueIsOk = canOnlyPlayThatCard ? (card.value == minValue) : (card.value >= minValue);
            if (valueIsOk) allValidCards.Add(card);
        }

        return allValidCards;
    }

    public InventorySlot GetCardSlot(Item card)
    {
        foreach(InventorySlot slot in slots)
        {
            if(slot != null && card == slot.item) 
                return slot;
        }
        return null;
    }

    public void SortHand()
    {
        slots.Sort(CompareSlots);
    }

    private int CompareSlots(InventorySlot sa, InventorySlot sb)
    {
        // Mettre les slots null à la fin
        if (sa == null && sb == null) return 0;
        if (sa == null) return 1;
        if (sb == null) return -1;

        Item a = sa.item;
        Item b = sb.item;

        // Mettre les items null (slot vide) à la fin
        if (a == null && b == null) return 0;
        if (a == null) return 1;
        if (b == null) return -1;

        //par valeur
        int valueCompare = b.value.CompareTo(a.value);
        if (valueCompare != 0)
            return valueCompare;

        //par couleur si égalité
        return a.color.CompareTo(b.color);
    }

}