using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Plant Data")]
public class PlantData : ScriptableObject
{
    [Header("Plant Data")]
    public int ID_Plant;
    public string PlantName;
    public float CropTime;
    public List<GameObject> PlantPrefab;
    public int MaxStage { get { return PlantPrefab.Count; } }

    [Header("Harvest Data")]
    public GameObject HarvestItem;
    public int HarvestAmount = 1;         

    public GameObject GetPlantByStage(int stage)
    {
        if (stage > MaxStage-1) return null;
        else
        {
            return PlantPrefab[stage];
        }
    }
}
