using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestInvnetoryDisplay : InventoryDisplay
{
    [SerializeField] private InventorySlot_UI slotPrefab;

    protected override void Start()
    {
        base.Start();
        this.transform.parent.gameObject.SetActive(false);
    }

    public override void AssignSlot(InventorySystem invToDisplay)
    {
        slotDictionary = new Dictionary<InventorySlot_UI, InventorySlot>();

        if (invToDisplay == null) return;

        for (int i = 0; i < invToDisplay.InventorySize; i++)
        {
            var uiSlot = Instantiate(slotPrefab, transform);
            slotDictionary.Add(uiSlot, invToDisplay.InventorySlots[i]);
        }
    }

    public void DisplayChestInventory(InventorySystem invToDisplay)
    {
        this.transform.parent.gameObject.SetActive(true);
        if (SlotDictionary == null)
        {
            AssignSlot(invToDisplay);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseChestUI()
    {
        this.transform.parent.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
