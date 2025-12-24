using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StaticInventoryDisplay : InventoryDisplay
{
    [SerializeField] private InventoryHolder inventoryHolder;
    [SerializeField] private InventorySlot_UI[] slots;
    [SerializeField] GameObject prefabSlotUI;

    protected override void Start()
    {
        if (inventoryHolder != null)
        {
            inventorySystem = inventoryHolder.InventorySystem;
            inventorySystem.OnInventorySlotChanged += UpdateSlot;
        }
        else Debug.LogWarning($"No inventory assigned to {this.gameObject}");

        AssignSlot(inventorySystem);
    }
    public override void AssignSlot(InventorySystem invToDisplay)
    {
        slotDictionary = new Dictionary<InventorySlot_UI, InventorySlot>();

        if (slots.Length != invToDisplay.InventorySize) Debug.Log($"Invnetory slots out of sync on{this.gameObject}");

        for (int i = 0; i < invToDisplay.InventorySize; i++)
        {
            slotDictionary.Add(slots[i], invToDisplay.InventorySlots[i]);
            slots[i].Init(invToDisplay.InventorySlots[i]);
        }
    }
}
