using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ItemSlotController : MonoBehaviour
{
    public ItemSlotView view;
    public GameObject thisGameObject;
    bool isSelected = false;
    private InventorySlot slot;
    public bool IsSelected { get { return isSelected; } }
    public InventorySlot Slot { get { return slot; } }

    public void Activate(bool activate) => thisGameObject.GetComponent<Button>().interactable = activate;


    public void SetSlot(InventorySlot slot, System.Action onClick)
    {
        this.slot = slot;
        view.SetIcon(slot.item.icon);
        view.SetOnClick(onClick);
    }
    public void Select(List<Item> selectedSlots)
    {
        if (!isSelected)
        {
            view.Select();
            isSelected = true;
            selectedSlots.Add(this.slot.item);
        }
        else
        {
            view.UnSelect();
            isSelected = false;
            selectedSlots.Remove(this.slot.item);
        }
    }

    public void YourTurn()
    {
        view.YourTurn();
    }

    public void NotYourTurn()
    {
        view.NotYourTurn();
    }

    public void ForceUnselect()
    {
        if (!isSelected) return;
        view.UnSelect();
        isSelected = false;
    }
    public void ClearSlot()
    {
        view.Clear();
        slot = null;
    }

}
