using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class HotbarController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StaticInventoryDisplay hotbarDisplay;   // hotbar (UI tĩnh)
    [SerializeField] private HandItemController handItem;
    [SerializeField] private InventoryHolder playerInventoryHolder;
    [SerializeField] private Color colorSelect;

    private int selectedIndex = 0;
    private InventorySystem inventorySystem;
    public InventorySystem InventorySystem => inventorySystem;

    public InventorySlot CurrentSelectedSlot
    {
        get
        {
            if (hotbarDisplay == null || hotbarDisplay.SlotDictionary == null)
                return null;

            int i = 0;
            foreach (var kvp in hotbarDisplay.SlotDictionary)
            {
                if (i == selectedIndex)
                    return kvp.Value;
                i++;
            }
            return null;
        }
    }

    private void Start()
    {
        StartCoroutine(InitHotbar());

        if (handItem == null) handItem = GetComponent<HandItemController>();

        if (hotbarDisplay == null)
        {
            Debug.LogWarning(" HotbarDisplay chưa được gán!");
            return;
        }

    }

    private void Update()
    {
        HandleHotbarSelection();
    }

    private IEnumerator InitHotbar()
    {
        // Chờ cho đến khi SlotDictionary được tạo
        while (hotbarDisplay == null || hotbarDisplay.SlotDictionary == null || hotbarDisplay.SlotDictionary.Count < hotbarDisplay.InventorySystem.InventorySize)
        {
            yield return null; // đợi 1 frame
        }

        inventorySystem = playerInventoryHolder.InventorySystem;

        hotbarDisplay.AssignSlot(inventorySystem);

        SelectSlot(0);

        Debug.Log("Hotbar đã khởi tạo xong và hiển thị item đầu tiên!");
    }

    private void HandleHotbarSelection()
    {
        // Cuộn chuột chọn ô
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0)
        {
            selectedIndex += (scroll > 0) ? -1 : 1;
            selectedIndex = Mathf.Clamp(selectedIndex, 0, hotbarDisplay.SlotDictionary.Count - 1);
        }
        SelectSlot(selectedIndex);

        // Phím số 1–8
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectSlot(0);
        else if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectSlot(1);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectSlot(2);
        else if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectSlot(3);
        else if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectSlot(4);
        else if (Keyboard.current.digit6Key.wasPressedThisFrame) SelectSlot(5);
        else if (Keyboard.current.digit7Key.wasPressedThisFrame) SelectSlot(6);
        else if (Keyboard.current.digit8Key.wasPressedThisFrame) SelectSlot(7);
    }

    private void SelectSlot(int index)
    {
        if (hotbarDisplay == null || hotbarDisplay.SlotDictionary == null)
        {
            Debug.LogWarning("HotbarDisplay hoặc SlotDictionary chưa sẵn sàng!");
            return;
        }

        selectedIndex = index;

        int i = 0;
        foreach (var slotUI in hotbarDisplay.SlotDictionary.Keys)
        {
            var image = slotUI.GetComponent<Image>();
            if (image != null)
                image.color = (i == selectedIndex) ? colorSelect : Color.white;
            i++;
        }

        //UpdateHeldItem();
        int j = 0;
        foreach (var kvp in hotbarDisplay.SlotDictionary)
        {
            if (j == selectedIndex)
            {
                InventorySlot slot = kvp.Value;
                InventoryItemData itemData = slot.InventoryItemData;

                //Gọi hàm trong HandItemController để cập nhật item cầm trên tay
                if (handItem != null) handItem.UpdateHeldItem(itemData);

                else Debug.LogWarning("HandItemController chưa được gán!");

                break;
            }
            j++;
        }
    }

    public InventorySlot GetSelectedSlot()
    {
        int i = 0;
        foreach (var kvp in hotbarDisplay.SlotDictionary)
        {
            if (i == selectedIndex)
                return kvp.Value;
            i++;
        }
        return null;
    }
}
