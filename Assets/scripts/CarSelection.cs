using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Needed for the Car Name text
using UnityEngine.UI; // Needed for the Sliders

public class CarSelection : MonoBehaviour
{
    [SerializeField] GameObject[] cars;
    int currentCarIndex = 0;

    [Header("UI Text References")]
    public TextMeshProUGUI carNameText;
    public TextMeshProUGUI speedNumText; // For the Speed Number
    public TextMeshProUGUI accelNumText; // For the Accel Number

    [Header("UI Slider References")]
    public Slider speedSlider;
    public Slider accelSlider;

    [Header("Car Data")]
    public CarData[] allCarStats;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        ShowCar(currentCarIndex);
    }

    public void NextCar()
    {
        currentCarIndex ++;
        if(currentCarIndex > cars.Length-1)
        {
            currentCarIndex = 0;
        }
        ShowCar(currentCarIndex);
    }

    public void PreviousCar()
    {
        currentCarIndex --;
        if (currentCarIndex < 0)
        {
            currentCarIndex = cars.Length - 1;
        }
        ShowCar(currentCarIndex);
    }
    void ShowCar(int index)
    {
        for (int i = 0; i < cars.Length; i++)
        {
            cars[i].SetActive(i == index);
        }

        if (allCarStats.Length > index)
        {
            // 1. Update the Car Name
            carNameText.text = allCarStats[index].carName;

            // 2. Update the Bars
            speedSlider.value = allCarStats[index].speedValue;
            accelSlider.value = allCarStats[index].accelValue;
            

            // 3. Update the Numbers next to the bars
            speedNumText.text = allCarStats[index].speedValue.ToString("0");
            accelNumText.text = allCarStats[index].accelValue.ToString("0.0"); // Shows decimals like 79.1
            
        }


    }

    public void SelectCar()
    {
        
        PlayerPrefs.SetInt("CarIndexValue", currentCarIndex);
        
    }

    [System.Serializable]
    public class CarData
    {
        public string carName;
        public float speedValue;
        public float accelValue;
        public float handleValue;
    }
}

