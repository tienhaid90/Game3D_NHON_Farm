using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventoy System/Inventory Item")]

public class InventoryItemData : ScriptableObject
{
    public int ID_Item;
    public string DisplayName;
    [TextArea(4, 4)]
    public string Description;
    public Sprite Icon;
    public int MaxStackSize;
    public int Price;
    public GameObject PrefabItem;
    public GameObject HandItem;
}
