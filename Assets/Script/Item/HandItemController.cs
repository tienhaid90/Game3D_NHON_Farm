using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandItemController : MonoBehaviour
{
    [Header("References")]
    public Transform handTransform;      // Tay ảo (nơi chứa các item)
    public Transform handBone;           // Xương tay thật trong rig (tùy chọn)
    public Vector3 handOffsetPosition;
    public Vector3 handOffsetRotation;

    private InventoryItemData currentItemData;
    public InventoryItemData CurrentItemData => currentItemData;
    private GameObject currentItemObject;

    private void LateUpdate()
    {
        UpdateHandTransform();
    }

    private void UpdateHandTransform()
    {
        if (handBone == null || handTransform == null) return;
        // Đồng bộ tay ảo với xương tay thật (nếu có)
        handTransform.position = handBone.position + handBone.TransformVector(handOffsetPosition);
        handTransform.rotation = handBone.rotation * Quaternion.Euler(handOffsetRotation);
    }

    public void UpdateHeldItem(InventoryItemData newItemData)
    {
        // Nếu item mới giống item hiện tại → bỏ qua, không làm gì
        if (currentItemData == newItemData)
            return;

        // Ẩn tất cả item trong tay
        foreach (Transform child in handTransform)
            child.gameObject.SetActive(false);

        if (newItemData == null)
        {
            currentItemData = null;
            currentItemObject = null;
            return;
        }

        currentItemData = newItemData;

        // Nếu item có prefab gán sẵn
        if (currentItemData.HandItem != null)
        {
            Transform existing = null;
            foreach (Transform child in handTransform)
            {
                if (child.name == currentItemData.HandItem.name)
                {
                    existing = child;
                    break;
                }
            }

            if (existing == null)
            {
                GameObject newItem = Instantiate(currentItemData.HandItem, handTransform);
                newItem.name = currentItemData.HandItem.name;
                existing = newItem.transform;
            }

            existing.gameObject.SetActive(true);
            currentItemObject = existing.gameObject;

            Debug.Log($"Đang cầm: {currentItemData.DisplayName}");
        }
        else
        {
            Debug.LogWarning($" Item '{currentItemData.DisplayName}' không có PrefabItem được gán!");
        }


    }
}
