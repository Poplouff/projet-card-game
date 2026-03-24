// Item.cs
using UnityEngine;
public class Item
{
    public string itemName;
    public int maxStack = 1;
    public GameObject prefab;
    public Sprite icon;

    public int value;
    public int color;


    public virtual void UseItem()
    {
        Debug.Log("Using item: " + itemName);
    }

    public Item(Sprite _icon, int _value, int _color)
    {
        icon = _icon;
        color = _color;
        value = _value;
    }
}