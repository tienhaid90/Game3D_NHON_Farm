using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public InventoryItemData ItemData;

    private Collider itemCollider;

    [SerializeField] private float rotationSpeed = 50f;   // tốc độ quay (độ/giây)

    private Vector3 startPos;
    private void Awake()
    {
        itemCollider = GetComponent<Collider>();
        if (itemCollider == null) gameObject.AddComponent<SphereCollider>();
        itemCollider = GetComponent<Collider>();
        itemCollider.isTrigger = true;

        startPos = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var inventory = other.transform.GetComponent<InventoryHolder>();
        if (!inventory) return;

        else if (inventory.InventorySystem.AddToInventory(ItemData, 1)) 
        {
            Destroy(this.transform.parent.gameObject);
        }
    }
}
