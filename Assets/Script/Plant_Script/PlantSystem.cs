using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantSystem : MonoBehaviour
{
    [SerializeField] private PlantData plantData;

    private int currentStage;
    private float currentTime;
    private GameObject currentPlant;

    private void Start()
    {
        TimeGrowingManager.instance.RegisterPlant(this);
        currentPlant = Instantiate(plantData.GetPlantByStage(currentStage), transform);
    }

    public void CheckPlant(float time)
    {
        currentTime += time;
        if (currentTime >= plantData.CropTime && currentStage < plantData.MaxStage)
        {
            currentStage++;
            currentTime = 0;
            Destroy(currentPlant);
            currentPlant = Instantiate(plantData.GetPlantByStage(currentStage-1), transform);
        }
    }

    public bool IsEnoughWater(PlantSystem plt)
    {
        return true;
    }
}
