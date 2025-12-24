using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemForSaleUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button sellButton;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI itemAmount;

    private InventoryItemData itemData;
    public InventoryItemData ItemData => itemData;

    private InventoryHolder playerInventory;
    private PlayerWallet playerWallet;
    private ShopInventoryDisplay shopUI;
    private InventorySlot slot;

    private List<InventorySlot> sourceSlots = new List<InventorySlot>();

    private void Update()
    {
        itemAmount.text = $"{(int)slider.value}/{slider.maxValue}";
        priceText.text = $"{ItemData.Price * (int)slider.value} đồng";
    }

    public void Setup(InventoryItemData data, InventoryHolder inventory, 
        PlayerWallet wallet, ShopInventoryDisplay shop,
        List<InventorySlot> inventorySlot, int totalAmount)
    {
        itemData = data;
        playerInventory = inventory;
        playerWallet = wallet;
        shopUI = shop;
        sourceSlots = inventorySlot;

        // Gán dữ liệu hiển thị
        icon.sprite = data.Icon;
        itemName.text = data.DisplayName;

        // Cấu hình slider theo stack của slot
        slider.minValue = 0;
        slider.maxValue = totalAmount;
        slider.value = totalAmount > 0 ? 1 : 0;

        priceText.text = $"{data.Price} đồng";

        sellButton.onClick.RemoveAllListeners();
        sellButton.onClick.AddListener(SellItem);
    }

    private void SellItem()
    {
        if (sourceSlots == null || sourceSlots.Count == 0)
        {
            Debug.LogWarning("Không tìm thấy vật phẩm để bán!");
            return;
        }

        int amountToSell = Mathf.FloorToInt(slider.value);

        if (amountToSell <= 0)
        {
            Debug.Log("Số lượng bán không hợp lệ!");
            return;
        }

        int remainingToSell = amountToSell;

        foreach (var sl in sourceSlots)
        {
            if (remainingToSell <= 0) break;

            int removeAmount = Mathf.Min(remainingToSell, sl.StackSize);
            sl.RemoveFromStack(removeAmount);
            remainingToSell -= removeAmount;

            if (sl.StackSize <= 0)
                playerInventory.InventorySystem.RemoveItemCompletely(sl);
            else
                playerInventory.InventorySystem.OnInventorySlotChanged?.Invoke(sl);
        }

        int totalCoins = itemData.Price * amountToSell;
        playerWallet.AddCoins(totalCoins);
        Debug.Log($"Bán {amountToSell}x {itemData.DisplayName}, nhận {totalCoins} Xu");

        shopUI.UpdateCoinText();
        shopUI.RefreshShopItems();
    }
}
