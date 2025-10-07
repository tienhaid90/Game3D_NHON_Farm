using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public InventoryItemData ItemData;

    private Collider itemCollider;

    private void Awake()
    {
        itemCollider = GetComponent<Collider>();
        itemCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        var inventory = other.transform.GetComponent<InventoryHolder>();
        if (!inventory) return;

        if (inventory.InventorySystem.AddToInventory(ItemData, 1)) 
        {
            //Destroy(this.transform.parent.gameObject);
            Destroy(this.gameObject);
        }
    }
}
