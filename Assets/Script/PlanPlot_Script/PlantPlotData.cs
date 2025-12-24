using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Plant Plot")]

public class PlantPlotData : ScriptableObject
{
    [Header("Prefabs cho từng trạng thái đất")]
    public GameObject barrenSoilPrefab;   // Đất cằn cỗi
    public GameObject drySoilPrefab;      // Đất khô
    public GameObject fertileSoilPrefab;  // Đất trồng được (có thể gieo hạt)

    [Header("Thời gian thay đổi trạng thái")]
    [Tooltip("Thời gian đất giữ nước (ngày)")]
    public float waterRetentionTime = 1f;

    [Tooltip("Thời gian đất khô dần và trở lại cằn cỗi (ngày)")]
    public float dryOutTime = 1f;

    [Header("Cấu hình chung")]
    public AudioClip hoeSound;
    public AudioClip waterSound;
    public AudioClip plantSound;

    [Header("Vị trí cây được gieo")]
    public Vector3 plantOffset = new Vector3(0, 0, 0);
}
