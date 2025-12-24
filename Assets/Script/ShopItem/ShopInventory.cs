using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ShopInventory : MonoBehaviour, IInteractable
{
    public UnityAction<IInteractable> OnInteractableComplete { get; set; }

    [SerializeField] private ShopInventoryDisplay shopDisplay;
    public bool KeepInteraction => true; // Giữ tương tác khi UI mở

    [Header("Danh sách vật phẩm mua được")]
    public List<InventoryItemData> itemsToBuy = new List<InventoryItemData>();

    [Header("Danh sách vật phẩm bán được")]
    public List<InventoryItemData> itemsForSale = new List<InventoryItemData>();

    private Interactor currentInteractor;

    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        currentInteractor = interactor;

        var invHolder = interactor.GetComponent<InventoryHolder>();
        var wallet = interactor.GetComponent<PlayerWallet>();

        if (invHolder != null && wallet != null && shopDisplay != null)
        {
            shopDisplay.DisplayShop(this, invHolder, wallet);
            interactSuccessful = true;
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogWarning("Thiếu InventoryHolder, Wallet hoặc ShopDisplay trên Shop!");
            interactSuccessful = false;
        }
    }

    public void EndInteraction()
    {
        shopDisplay?.CloseShopUI();

        if (currentInteractor != null)
        {
            currentInteractor.IsInteracting = false; // ✅ reset ở đây
            currentInteractor = null;
            Time.timeScale = 1f;
        }
    }
}
