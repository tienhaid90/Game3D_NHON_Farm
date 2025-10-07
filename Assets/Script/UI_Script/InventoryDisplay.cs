using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InventoryDisplay : MonoBehaviour
{
    [SerializeField] MouseItemData mouseInventoryItem;

    protected InventorySystem inventorySystem;
    protected Dictionary<InventorySlot_UI, InventorySlot> slotDictionary;
    public InventorySystem InventorySystem => inventorySystem;
    public Dictionary<InventorySlot_UI, InventorySlot> SlotDictionary => slotDictionary;

    protected virtual void Start()
    {

    }

    public abstract void AssignSlot(InventorySystem invToDisplay);

    protected virtual void UpdateSlot(InventorySlot updateSlot)
    {
        foreach(var slot in SlotDictionary)
        {
            if(slot.Value == updateSlot)
            {
                slot.Key.UpdateUISlot(updateSlot);
            }
        }
    }

    public void SlotClicked(InventorySlot_UI clickedUISlot)
    {
        bool isShiftPressed = Keyboard.current.leftShiftKey.isPressed;

        if(clickedUISlot.AssignedInventorySlot.InventoryItemData != null && mouseInventoryItem.AssignedInventorySlot.InventoryItemData == null)
        {
            if(isShiftPressed)
            {
                clickedUISlot.AssignedInventorySlot.SplitStack(out InventorySlot haftStack);
                clickedUISlot.UpdateUISlot();
                mouseInventoryItem.UpdateMouseSlot(haftStack);
                return;
            }
            else
            {
                mouseInventoryItem.UpdateMouseSlot(clickedUISlot.AssignedInventorySlot);
                clickedUISlot.ClearSlot();
                return;
            }
        }

        if(clickedUISlot.AssignedInventorySlot.InventoryItemData == null && mouseInventoryItem.AssignedInventorySlot.InventoryItemData != null)
        {
            clickedUISlot.AssignedInventorySlot.AssignItem(mouseInventoryItem.AssignedInventorySlot);
            clickedUISlot.UpdateUISlot();
            mouseInventoryItem.ClearSlot();
            return;
        }

        if (clickedUISlot.AssignedInventorySlot.InventoryItemData != null && mouseInventoryItem.AssignedInventorySlot.InventoryItemData != null)
        {
            bool isSameItem = (clickedUISlot.AssignedInventorySlot.InventoryItemData == mouseInventoryItem.AssignedInventorySlot.InventoryItemData);
            if (isSameItem && clickedUISlot.AssignedInventorySlot.RoomLeftInStack(mouseInventoryItem.AssignedInventorySlot.StackSize))
            {
                clickedUISlot.AssignedInventorySlot.AddToStack(mouseInventoryItem.AssignedInventorySlot.StackSize);
                clickedUISlot.UpdateUISlot();

                mouseInventoryItem.ClearSlot();
                return;
            }
            else if(isSameItem && !clickedUISlot.AssignedInventorySlot.RoomLeftInStack(mouseInventoryItem.AssignedInventorySlot.StackSize, out int leftInStack))
            {
                if (leftInStack < 1) SwapSlots(clickedUISlot);

                else 
                {
                    int remainingOnMouse = mouseInventoryItem.AssignedInventorySlot.StackSize - leftInStack;

                    clickedUISlot.AssignedInventorySlot.AddToStack(leftInStack);
                    clickedUISlot.UpdateUISlot();

                    var newItem = new InventorySlot(mouseInventoryItem.AssignedInventorySlot.InventoryItemData, remainingOnMouse);
                    mouseInventoryItem.ClearSlot();
                    mouseInventoryItem.UpdateMouseSlot(newItem);
                    return;
                }
            }

            if (!isSameItem)
            {
                SwapSlots(clickedUISlot);
                return;
            }
        }
    }

    public void SwapSlots(InventorySlot_UI clickedSlot)
    {
        var cloneSlot = new InventorySlot(mouseInventoryItem.AssignedInventorySlot.InventoryItemData, mouseInventoryItem.AssignedInventorySlot.StackSize);
        mouseInventoryItem.ClearSlot();

        mouseInventoryItem.UpdateMouseSlot(clickedSlot.AssignedInventorySlot);

        clickedSlot.ClearSlot();

        clickedSlot.AssignedInventorySlot.AssignItem(cloneSlot);
        clickedSlot.UpdateUISlot() ;
    }
}
