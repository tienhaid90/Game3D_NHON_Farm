using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Plant System")]
public class PlantData : ScriptableObject
{
    public int ID_Plant;
    public string PlantName;
    public float CropTime;
    public float DeathTime;
    public List<GameObject> PlantPrefab;
    public int MaxStage { get { return PlantPrefab.Count; } }

    public GameObject GetPlantByStage(int stage)
    {
        if(stage >= MaxStage) return null;
        else
        {
            return PlantPrefab[stage];
        }
    }
}
