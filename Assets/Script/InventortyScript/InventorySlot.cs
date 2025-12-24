using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot 
{
    [SerializeField] private InventoryItemData inventoryItemData;
    [SerializeField] private int stackSize;

    public InventoryItemData InventoryItemData => inventoryItemData;
    public int StackSize => stackSize;

    public InventorySlot(InventoryItemData source, int amount)
    {
        inventoryItemData = source;
        stackSize = amount;
    }

    public InventorySlot()
    {
        ClearSlot();
    }

    public void AssignItem(InventorySlot invSlot)
    {
        if(inventoryItemData == invSlot.InventoryItemData) AddToStack(invSlot.stackSize);
        else
        {
            inventoryItemData = invSlot.InventoryItemData;
            stackSize = 0;
            AddToStack(invSlot.stackSize);
        }
    }

    public void ClearSlot()
    {
        inventoryItemData = null;
        stackSize = -1;
    }

    public bool RoomLeftInStack(int amountToAdd, out int amountRemaining)
    {
        amountRemaining = InventoryItemData.MaxStackSize - stackSize;
        return RoomLeftInStack(amountToAdd);
    }

    public bool RoomLeftInStack(int amountToAdd)
    {
        if (stackSize + amountToAdd <= InventoryItemData.MaxStackSize) return true;
        else return false;
    }

    public void UpdateInventorySlot(InventoryItemData data, int amount)
    {
        inventoryItemData = data;
        stackSize = amount;
    }

    public void AddToStack(int amount)
    {
        stackSize += amount;
    }

    public void RemoveFromStack(int amount)
    {
        stackSize -= amount;
        if(stackSize <= 0)
        {
            ClearSlot();
        }
    }

    public bool SplitStack(out InventorySlot splitStack)
    {
        if(stackSize <=1)
        {
            splitStack = new InventorySlot(inventoryItemData, stackSize);
            ClearSlot();
            return true;
        }
        int haftStack = Mathf.RoundToInt(stackSize / 2);
        RemoveFromStack(haftStack);

        splitStack = new InventorySlot(inventoryItemData, haftStack);
        return true;
    }
}
