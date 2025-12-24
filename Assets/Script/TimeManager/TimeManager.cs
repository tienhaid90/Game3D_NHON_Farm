using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [Header("Time Settings")]
    public float timeScale = 60f; // 1 giây thật = 1 phút trong game
    public float secondsPerDay = 24 * 60 * 60f; // 24h trong game = 1 ngày
    public float currentTime; // thời gian hiện tại trong ngày (tính bằng giây)
    public int currentDay = 1;
    public bool isNight = false;

    [Header("Lighting Settings")]
    public Light sunLight;
    public Gradient sunColor; // màu ánh sáng theo thời gian (tuỳ chọn)
    public AnimationCurve sunRotationCurve; // góc chiếu mặt trời trong ngày
    public float dayStartTime = 6f; // 6 giờ sáng
    public float nightStartTime = 18f; // 6 giờ tối

    [Header("Systems to Update")]
    private List<PlantSystem> allPlants = new List<PlantSystem>();
    private List<PlantingSpot> allSoil = new List<PlantingSpot>();

    [Header("Events")]
    public UnityEvent OnDayPassed;
    public UnityEvent OnNightStarted;
    public UnityEvent OnMorningStarted;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Update()
    {
        UpdateGameTime();
        UpdateLighting();
        UpdatePlantsAndSoil();
    }

    //Quản lý thời gian trong ngày
    private void UpdateGameTime()
    {
        currentTime += Time.deltaTime * timeScale;

        // Khi hết 1 ngày
        if (currentTime >= secondsPerDay)
        {
            currentTime = 0;
            currentDay++;
            OnDayPassed?.Invoke();
        }

        float currentHour = GetCurrentHour();
        if (!isNight && currentHour >= nightStartTime)
        {
            isNight = true;
            OnNightStarted?.Invoke();
            Debug.Log("Trời chuyển sang đêm");
        }
        else if (isNight && currentHour < dayStartTime)
        {
            isNight = false;
            OnMorningStarted?.Invoke();
            Debug.Log("Bình minh lên");
        }
    }

    //Cập nhật ánh sáng mặt trời
    private void UpdateLighting()
    {
        if (sunLight == null) return;

        float timeNormalized = currentTime / secondsPerDay;
        sunLight.transform.rotation = Quaternion.Euler(new Vector3(timeNormalized * 360f - 90f, 170f, 0));
        if (sunColor != null) sunLight.color = sunColor.Evaluate(timeNormalized);
    }

    //Cập nhật cây trồng & đất mỗi frame
    private void UpdatePlantsAndSoil()
    {
        foreach (var plant in allPlants)
        {
            if (plant != null)
            {
                //if (plant.IsEnoughWater(plant) && plant.plantData != null) 
                plant.CheckPlant();
            }
            else plant.KeepStage(plant, plant.currentStage);
               
        }

        foreach (var soil in allSoil)
        {
            if (soil != null)
            {
                // Cho phép đất xử lý khô/nứt theo thời gian
                soil.UpdateSoil();
            }
        }
    }

    //Ngủ để skip qua ngày mới
    public void SleepUntilMorning()
    {
        // Skip toàn bộ phần còn lại của ngày
            currentTime = dayStartTime * 60 * 60f;
            currentDay++;

            UpdateGameTime();
            UpdatePlantsAndSoil();

    }

    //Đăng ký đối tượng cần theo dõi
    public void RegisterPlant(PlantSystem plant)
    {
        if (!allPlants.Contains(plant))
            allPlants.Add(plant);
    }

    public void UnregisterPlant(PlantSystem plant)
    {
        if (allPlants.Contains(plant))
            allPlants.Remove(plant);
    }

    public void RegisterSoil(PlantingSpot soil)
    {
        if (!allSoil.Contains(soil))
            allSoil.Add(soil);
    }

    public void UnregisterSoil(PlantingSpot soil)
    {
        if (allSoil.Contains(soil))
            allSoil.Remove(soil);
    }

    //Lấy giờ hiện tại trong ngày
    public float GetCurrentHour()
    {
        return (currentTime / secondsPerDay) * 24f;
    }
}
