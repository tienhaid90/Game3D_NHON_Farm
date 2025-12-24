using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarItemDropper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HotbarController hotbarController;  // Tham chiếu đến hotbar
    [SerializeField] private Transform dropPoint;                // Vị trí spawn item (trước mặt player)
    [SerializeField] private float dropForce = 8f;               // Lực ném item

    private void Start()
    {
        if (hotbarController == null)
            hotbarController = GetComponent<HotbarController>();
    }

    private void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            TryDropSelectedItem();
        }
    }

    private void TryDropSelectedItem()
    {
        if (hotbarController == null) return;

        var slot = hotbarController.GetSelectedSlot();
        if (slot == null || slot.InventoryItemData == null)
        {
            Debug.Log("Không có vật phẩm nào để drop!");
            return;
        }

        InventoryItemData itemData = slot.InventoryItemData;

        if (itemData.PrefabItem == null)
        {
            Debug.LogWarning($"Item '{itemData.DisplayName}' không có PrefabItem để thả ra thế giới!");
            return;
        }

        //Tạo vật phẩm trong thế giới
        GameObject droppedItem = Instantiate(
            itemData.PrefabItem,
            dropPoint.position + dropPoint.forward * 0.3f,
            Quaternion.identity
        );

        // Nếu có rigidbody, ném nhẹ ra phía trước
        Rigidbody rb = droppedItem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(dropPoint.transform.forward * dropForce, ForceMode.Impulse);
        }

        //Giảm số lượng item trong inventory
        slot.RemoveFromStack(1);
        if (slot.StackSize <= 0)
        {
            hotbarController.InventorySystem.RemoveItemCompletely(slot);
        }
        else
        {
            hotbarController.InventorySystem.OnInventorySlotChanged?.Invoke(slot);
        }

        Debug.Log($"Drop item: {itemData.DisplayName}");
    }
}
