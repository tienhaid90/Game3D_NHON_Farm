using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemToBuyUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Button buyButton;

    private InventoryItemData itemData;
    private InventoryHolder playerInventory;
    private PlayerWallet playerWallet;
    private ShopInventoryDisplay shopUI;

    public void Setup(InventoryItemData data, InventoryHolder inventory, PlayerWallet wallet, ShopInventoryDisplay shop)
    {
        itemData = data;
        playerInventory = inventory;
        playerWallet = wallet;
        shopUI = shop;

        icon.sprite = data.Icon;
        itemName.text = data.DisplayName;
        priceText.text = $"{data.Price} đồng";
        contentText.text = $"{data.Description}";

        buyButton.onClick.AddListener(BuyItem);
    }

    private void BuyItem()
    {
        if (playerWallet == null || playerInventory == null)
        {
            Debug.LogWarning("ShopItemUI: Thiếu tham chiếu tới ví hoặc inventory!");
            return;
        }

        // Kiểm tra ví trước
        if (playerWallet.CurrentCoins < itemData.Price)
        {
            Debug.Log("Không đủ Xu để mua vật phẩm này!");
            return;
        }

        // Kiểm tra hotbar/inventory còn chỗ trống không
        var invSystem = playerInventory.InventorySystem;
        if (!invSystem.HasFreeSlot(out _))
        {
            Debug.Log("Hotbar đã đầy, không thể mua thêm vật phẩm!");
            return;
        }

        // Nếu còn chỗ và đủ tiền → mua thành công
        bool added = invSystem.AddToInventory(itemData, 1);
        if (added)
        {
            playerWallet.SpendCoins(itemData.Price);
            Debug.Log($"Mua thành công: {itemData.DisplayName} (-{itemData.Price} Xu)");
        }
        else
        {
            Debug.LogWarning("Không thể thêm vật phẩm vào inventory, mua thất bại!");
        }
        shopUI.UpdateCoinText();
        shopUI.RefreshShopItems();
    }
}
