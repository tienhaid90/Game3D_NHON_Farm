using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Events;

public enum SoilState { Barren, Dry, Fertile }

public class PlantingSpot : MonoBehaviour, IInteractable
{
    [Header("References")]
    public Transform soilSpawnPoint;
    public Transform plantSpawnPoint;
    public PlantPlotData plotData;

    [Header("Canvas")]
    public CanvasPlotController canvasPlotController;

    [Header("Runtime State")]
    public SoilState currentState = SoilState.Barren;

    private GameObject currentSoil;
    private GameObject currentPlant;
    private PlantSystem plantSystem;

    private float currentTime;
    private float currentDay;

    private float dayChageDry;
    private float hourChageDry;
    private float dayChageBarren;
    private float hourChageBarren;

    private float changeDryTime;
    private float changeBarrenTime;

    public UnityAction<IInteractable> OnInteractableComplete { get; set; }
    public bool KeepInteraction => false;

    public bool IsEmpty => currentState == SoilState.Fertile && currentPlant == null;

    private void Start()
    {
        UpdateSoilVisual();
        TimeManager.Instance.RegisterSoil(this);

        UpdateTimeChangeSoil();
        canvasPlotController = GetComponentInChildren<CanvasPlotController>();
    }

    public void UpdateSoil()
    {
        if(currentPlant == null) canvasPlotController.HideCanvasGrowing();

        canvasPlotController.CheckState(currentState);

        if (currentState == SoilState.Fertile)
        {
            if(!IsEmpty) // ô có cây thì ẩn canvas
            {
                canvasPlotController.HideCanvasPlot();
            }

            if (TimeManager.Instance.currentDay >= dayChageDry && TimeManager.Instance.GetCurrentHour() >= hourChageDry)
            {
                ChangeState(SoilState.Dry);
                UpdateTimeChangeSoil();
            }
            return;
        }
        else if (currentState == SoilState.Dry)
        {
            if (TimeManager.Instance.currentDay >= dayChageBarren && TimeManager.Instance.GetCurrentHour() >= hourChageBarren)
            {
                ChangeState(SoilState.Barren);
            }
            return;
        }
        else
        {
            UpdateTimeChangeSoil();
        }
    }

    private void UpdateTimeChangeSoil()
    {
        float startTime = TimeManager.Instance.GetCurrentHour() + TimeManager.Instance.currentDay * 24;

        changeDryTime = startTime + plotData.waterRetentionTime;
        dayChageDry = Mathf.Floor(changeDryTime / 24f);
        hourChageDry = changeDryTime % 24f;

        changeBarrenTime = startTime + plotData.dryOutTime;
        dayChageBarren = Mathf.Floor(changeBarrenTime / 24f);
        hourChageBarren = changeBarrenTime % 24f;
    }

    public void Interact(Interactor interactor, out bool interactSuccessful)
    {
        var handItem = interactor.handItemController?.CurrentItemData;
        var seedSlot = interactor.CurrentSelectedSlot;
        var playerInventory = interactor.GetComponent<InventoryHolder>()?.InventorySystem;

        //Nếu đang cầm cuốc → chuyển đất cằn cỗi → đất khô
        if (currentState == SoilState.Barren && handItem != null && handItem.DisplayName.ToLower().Contains("cuốc"))
        {
            ChangeState(SoilState.Dry);
            PlaySound(plotData.hoeSound);
            interactSuccessful = true;

            currentTime = TimeManager.Instance.currentTime;
            currentDay = TimeManager.Instance.currentDay;
            return;
        }

        //Nếu đang cầm bình tưới → chuyển đất khô → đất trồng được
        if (currentState == SoilState.Dry && handItem != null && handItem.DisplayName.ToLower().Contains("bình tưới"))
        {
            ChangeState(SoilState.Fertile);
            PlaySound(plotData.waterSound);
            interactSuccessful = true;

            currentTime = TimeManager.Instance.currentTime;
            currentDay = TimeManager.Instance.currentDay;

            return;
        }

        //Nếu là đất trồng được → gieo hạt (Plant GameObject)
        if (currentState == SoilState.Fertile && handItem != null && handItem.DisplayName.ToLower().Contains("hạt"))
        {
            TryPlantSeed(handItem, seedSlot, playerInventory);
            PlaySound(plotData.plantSound);
            interactSuccessful = true;
            return;
        }

        //Nếu có cây → có thể thu hoạch hoặc tưới
        if (currentPlant != null)
        {
            var plant = currentPlant.GetComponent<PlantSystem>();
            if (plant != null)
            {
                Debug.Log($"Cây '{plant.name}' đang phát triển ở {name}");
            }
        }

        Debug.Log("Không thể tương tác trong trạng thái hiện tại.");
        interactSuccessful = false;
    }

    public void EndInteraction()
    {
        OnInteractableComplete?.Invoke(this);
    }

    private void ChangeState(SoilState newState)
    {
        currentState = newState;
        UpdateSoilVisual();

        Debug.Log($"Ô đất {name} chuyển sang trạng thái: {newState}");
    }

    private void UpdateSoilVisual()
    {
        if (currentSoil != null)
            Destroy(currentSoil);

        GameObject prefab = GetSoilPrefab(currentState);
        if (prefab != null)
        {
            currentSoil = Instantiate(prefab, soilSpawnPoint.position, Quaternion.identity, transform);
        }
    }

    private GameObject GetSoilPrefab(SoilState state)
    {
        switch (state)
        {
            case SoilState.Barren: return plotData.barrenSoilPrefab;
            case SoilState.Dry: return plotData.drySoilPrefab;
            case SoilState.Fertile: return plotData.fertileSoilPrefab;
            default: return null;
        }
    }

    private void TryPlantSeed(InventoryItemData seedItem, InventorySlot seedSlot, InventorySystem playerInventory)
    {
        if (currentPlant != null)
        {
            Debug.Log("Ô đất này đã có cây!");
            return;
        }

        // Tạo cây mới từ prefab trong PlantData
        PlantData plantData = Resources.Load<PlantData>($"ScriptableObject/Plant/{seedItem.ID_Item}");
        if (plantData == null)
        {
            Debug.LogWarning($"Không tìm thấy PlantData cho ID {seedItem.ID_Item}");
            return;
        }

        GameObject plantObj = new GameObject($"Plant_{plantData.PlantName}");
        plantObj.transform.position = plantSpawnPoint.position + plotData.plantOffset;
        plantObj.transform.SetParent(transform);

        plantSystem = plantObj.AddComponent<PlantSystem>();
        plantSystem.SetPlantData(plantData);

        currentPlant = plantObj;

        if (seedSlot != null)
        {
            seedSlot.RemoveFromStack(1);

            // Nếu hết hạt → clear slot
            if (seedSlot.StackSize <= 0)
            {
                playerInventory.RemoveItemCompletely(seedSlot);
            }
            else
            {
                playerInventory.OnInventorySlotChanged?.Invoke(seedSlot);
            }
        }
        Debug.Log($"Đã gieo {plantData.PlantName} tại {name}");
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(1, 0.1f, 1));
    }
#endif
}