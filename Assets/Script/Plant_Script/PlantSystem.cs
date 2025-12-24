using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlantSystem : MonoBehaviour
{
    [Header("Plant System")]
    public PlantData plantData;
    public int currentStage;
    //public float growthRate = 1f; //phát triển sau

    [Range(0f, 1f)]
    public float growthProgress = 0f;

    public CanvasPlotController canvasPlotController;

    private float nextStageTime;

    private bool isPaused = false; // đang bị thiếu nước
    private float pausedTime = 0f; // lưu tổng giờ tại thời điểm bị khô
    private float stageStartTime;    // Thời điểm bắt đầu stage hiện tại

    private GameObject currentPlant;

    public UnityAction<IInteractable> OnInteractableComplete { get ; set ; }

    public bool KeepInteraction => false;

    private PlantingSpot SpotParent;

    private void Start()
    {
        currentPlant = Instantiate(plantData.GetPlantByStage(currentStage), transform);

        TimeManager.Instance.RegisterPlant(this);

        SpotParent = transform.parent.GetComponent<PlantingSpot>();

        canvasPlotController = this.gameObject.transform.parent.GetComponentInChildren<CanvasPlotController>();
    }

    private void OnEnable()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public void CheckPlant()
    {
        float currentTotalHours = TimeManager.Instance.currentDay * 24f + TimeManager.Instance.GetCurrentHour();

        if (SpotParent != null && SpotParent.currentState != SoilState.Fertile)
        {
            if (!isPaused)
            {
                pausedTime = currentTotalHours;
                isPaused = true;
                Debug.Log($"Cây {plantData.PlantName} tạm dừng phát triển vì thiếu nước!");
            }
            return;
        }

        // Nếu vừa được tưới lại → tiếp tục phát triển, bù phần thời gian dừng
        if (isPaused && SpotParent.currentState == SoilState.Fertile)
        {
            float pausedDuration = currentTotalHours - pausedTime;
            nextStageTime += pausedDuration; // Dời thời gian hoàn thành stage
            stageStartTime += pausedDuration; // Dời cả thời điểm bắt đầu stage để giữ tiến trình đúng
            isPaused = false;
        }

        // Tính tiến độ (0 → 1)
        float stageDuration = nextStageTime - stageStartTime;
        growthProgress = Mathf.Clamp01((currentTotalHours - stageStartTime) / stageDuration);

        // Nếu đạt 100% → qua stage kế tiếp
        if (growthProgress >= 1f && currentStage < plantData.MaxStage - 1)
        {
            NextStage(currentTotalHours);
        }
        else if (currentStage >= plantData.MaxStage - 1)
        {
            growthProgress = 1f;
            KeepStage(this, plantData.MaxStage - 1);
        }

        canvasPlotController.CheckGrowth(this);
    }

    private void NextStage(float currentTotalHours)
    {
        currentStage++;
        growthProgress = 0f;

        Destroy(currentPlant);
        currentPlant = Instantiate(plantData.GetPlantByStage(currentStage), transform);

        UpdateTimeNextStage(currentTotalHours);
    }

    public void KeepStage(PlantSystem keepPlant, int stage)
    {
        keepPlant.currentStage = stage;
    }

    public void SetPlantData(PlantData data)
    {
        plantData = data;
        currentStage = 0;
        growthProgress = 0f;

        float currentTotalHours = TimeManager.Instance.currentDay * 24f + TimeManager.Instance.GetCurrentHour();
        stageStartTime = currentTotalHours;
        nextStageTime = currentTotalHours + plantData.CropTime;

        isPaused = false;
    }

    public void UpdateTimeNextStage(float currentTotalHours)
    {
        stageStartTime = currentTotalHours;
        nextStageTime = currentTotalHours + plantData.CropTime;
    }
}
