using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasPlotController : MonoBehaviour
{
    [SerializeField] Image imageBaren;
    [SerializeField] Image imageDry;
    [SerializeField] Image imageFertile;

    [SerializeField] Image growthProgress;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Image image_Harvest;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        SetupGrowthProgress();

        HideCanvasPlot();
        HideCanvasGrowing();
    }

    void LateUpdate()
    {
        transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
                         mainCamera.transform.rotation * Vector3.up);
    }

    public void CheckState(SoilState currentState)
    {
        if (currentState == SoilState.Barren)
        {
            imageBaren.gameObject.SetActive(true);
            imageDry.gameObject.SetActive(false);
            imageFertile.gameObject.SetActive(false);
        }
        else if (currentState == SoilState.Dry)
        {
            imageBaren.gameObject.SetActive(false);
            imageDry.gameObject.SetActive(true);
            imageFertile.gameObject.SetActive(false);
        }
        else
        {
            imageBaren.gameObject.SetActive(false);
            imageDry.gameObject.SetActive(false);
            imageFertile.gameObject.SetActive(true);
        }
    }

    public void CheckGrowth(PlantSystem plantSystem)
    {
        if (plantSystem.currentStage == plantSystem.plantData.MaxStage - 1)
        {
            image_Harvest.gameObject.SetActive(true);
            text.gameObject.SetActive(true);
            text.text = $"{plantSystem.plantData.PlantName} đã trưởng thành";
            growthProgress.gameObject.SetActive (false);
        }
        else
        {
            image_Harvest.gameObject.SetActive(false);
            text.gameObject.SetActive(true);
            text.text = $"{plantSystem.plantData.PlantName} đang phát triển";

            growthProgress.gameObject.SetActive(true);
            growthProgress.fillAmount = plantSystem.growthProgress;
        }

    }

    public void HideCanvasPlot()
    {
        imageBaren.gameObject.SetActive(false);
        imageDry.gameObject.SetActive(false);
        imageFertile.gameObject.SetActive(false);
    }

    public void HideCanvasGrowing()
    {
        growthProgress.gameObject.SetActive(false);
        text.gameObject.SetActive(false);
        image_Harvest.gameObject.SetActive(false);
    }

    private void SetupGrowthProgress()
    {
        growthProgress.type = Image.Type.Filled;
        growthProgress.fillMethod = Image.FillMethod.Horizontal;
    }
}
