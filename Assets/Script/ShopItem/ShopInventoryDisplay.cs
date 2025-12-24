using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopInventoryDisplay : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;            // Panel UI chứa toàn bộ cửa hàng

    [SerializeField] private Transform itemBuyListParent;        // Content trong ScrollView
    [SerializeField] private Transform itemSellListParent;        // Content trong ScrollView

    [SerializeField] private GameObject shopItemBuyPrefab;       // Prefab mỗi item
    [SerializeField] private GameObject shopItemSellPrefab;       // Prefab mỗi item

    [SerializeField] private TextMeshProUGUI coinText;        // Hiển thị Xu của người chơi

    [Header("Runtime References")]
    private InventoryHolder playerInventory;
    private PlayerWallet playerWallet;
    private ShopInventory currentShop;

    private readonly List<GameObject> spawnedItemsToBuy = new List<GameObject>();
    private readonly List<GameObject> spawnedItemsForSale = new List<GameObject>();



    private void Awake()
    {
        shopPanel.SetActive(false);
    }

    public void DisplayShop(ShopInventory shop, InventoryHolder inventory, PlayerWallet wallet)
    {
        currentShop = shop;
        playerInventory = inventory;
        playerWallet = wallet;

        shopPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        RefreshShopItems();
        UpdateCoinText();
    }

    public void RefreshShopItems()
    {
        // Xoá danh sách cũ
        foreach (var obj in spawnedItemsToBuy)
            Destroy(obj);
        spawnedItemsToBuy.Clear();

        foreach (var obj in spawnedItemsForSale)
            Destroy(obj);
        spawnedItemsForSale.Clear();

        // Tạo danh sách vật phẩm mua được
        foreach (var itemData in currentShop.itemsToBuy)
        {
            if (itemData == null) continue;

            GameObject newItem = Instantiate(shopItemBuyPrefab, itemBuyListParent);
            spawnedItemsToBuy.Add(newItem);

            var ui = newItem.GetComponent<ItemToBuyUI>();
            ui.Setup(itemData, playerInventory, playerWallet, this);
        }
        // Tạo danh sách vật phẩm bán được
        if (playerInventory != null && playerInventory.InventorySystem != null)
        {
            foreach (var itemData in currentShop.itemsForSale)
            {
                if (itemData == null) continue;

                // Gộp số lượng item trùng nhau
                List<InventorySlot> matchingSlots = new List<InventorySlot>();
                int totalAmount = 0;

                foreach (var slot in playerInventory.InventorySystem.InventorySlots)
                {
                    if (slot.InventoryItemData == itemData)
                    {
                        matchingSlots.Add(slot);
                        totalAmount += slot.StackSize;
                    }
                }

                //Luôn hiển thị UI kể cả khi không có item (totalAmount = 0)
                GameObject newItem = Instantiate(shopItemSellPrefab, itemSellListParent);
                spawnedItemsForSale.Add(newItem);

                var ui = newItem.GetComponent<ItemForSaleUI>();
                ui.Setup(itemData, playerInventory, playerWallet, this, matchingSlots, totalAmount);
            }
        }
    }

    public void UpdateCoinText()
    {
        if (playerWallet != null && coinText != null)
            coinText.text = $"Tài sản: {playerWallet.CurrentCoins} đồng";
    }

    public void CloseShopUI()
    {
        if (!shopPanel.activeSelf) return;

        shopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
