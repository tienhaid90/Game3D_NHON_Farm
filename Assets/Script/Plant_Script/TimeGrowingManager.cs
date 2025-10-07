using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeGrowingManager : MonoBehaviour
{
    private List<PlantSystem> plantObject = new List<PlantSystem>();

    public static TimeGrowingManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Update()
    {
        foreach(PlantSystem plant in plantObject)
        {
            plant.CheckPlant(Time.deltaTime);
        }
    }

    public void RegisterPlant(PlantSystem plantSystem)
    {
        plantObject.Add(plantSystem);
    }

    public void UnregisterPlant(PlantSystem plantSystem)
    {
        plantObject.Remove(plantSystem);
    }
}
