using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class ChestInventory : InventoryHolder, IInteractable
{
    public UnityAction<IInteractable> OnInteractableComplete { get; set; }

    [SerializeField] private ChestInvnetoryDisplay chestPanel;
    public bool KeepInteraction => true;

    private Interactor currentChest;

    private void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        Time.timeScale = 0f;
        OnDynamicInventoryDisplayRequested?.Invoke(inventorySystem);

        if (chestPanel != null)
        {
            currentChest = interactor;
            interactSuccessful = true;

            chestPanel.DisplayChestInventory(inventorySystem);
            return;
        }
        interactSuccessful = false;
    }

    public void EndInteraction()
    {
        Time.timeScale = 1f;

        chestPanel?.CloseChestUI();

        currentChest.IsInteracting = false;
    }
}
