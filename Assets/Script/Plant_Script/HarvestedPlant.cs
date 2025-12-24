using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.Timeline.Actions.MenuPriority;

public class HarvestedPlant : MonoBehaviour, IInteractable
{
    public UnityAction<IInteractable> OnInteractableComplete { get ; set; }

    public bool KeepInteraction => false;

    private PlantSystem plantSystem;

    private void OnEnable()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        plantSystem = transform.parent.GetComponent<PlantSystem>();
    }

    public void EndInteraction()
    {

    }

    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        var handItem = interactor.handItemController?.CurrentItemData;

        if (handItem != null && handItem.DisplayName.ToLower().Contains("liềm"))
        {
            Harvest(interactor);
            interactSuccessful = true;
            return;
        }
        interactSuccessful = false;
    }

    private void Harvest(Interactor interactor)
    {
        var playerInventory = interactor.GetComponent<InventoryHolder>()?.InventorySystem;
        if (playerInventory == null)
        {
            Debug.LogWarning("Không tìm thấy Inventory của người chơi!");
            return;
        }

        if (plantSystem.plantData.HarvestItem != null)
        {
            for (int i = 0; i < plantSystem.plantData.HarvestAmount; i++)
            {
                GameObject droppedItem = Instantiate(
                plantSystem.plantData.HarvestItem,
                this.transform.position + Vector3.up * 1.5f,
                Quaternion.identity);

            }
        }

        // Xoá cây sau khi thu hoạch
        TimeManager.Instance.UnregisterPlant(plantSystem);
        Destroy(this.transform.parent.gameObject);
    }
}
