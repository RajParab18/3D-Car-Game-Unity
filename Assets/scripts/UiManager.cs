using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UiManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI SpeedText;
    [SerializeField] TextMeshProUGUI distanceText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highScoreText;


    [SerializeField] TextMeshProUGUI totalScoreText;
    [SerializeField] TextMeshProUGUI totalDistanceText;
    [SerializeField] TextMeshProUGUI maximumSpeedText;


    [SerializeField] CarController carController;
    [SerializeField] GameObject gameOverPanel;


    [SerializeField] GameObject speedIcon;
    [SerializeField] GameObject distanceIcon;
    [SerializeField] GameObject scoreIcon; 

    private float speed = 0f; 
    private float distance = 0f;
    private float score;

    // Start is called before the first frame update
    void Start()

    {
        gameOverPanel.SetActive(false); 
        speedIcon.SetActive(true);
        distanceIcon.SetActive(true);
        scoreIcon.SetActive(true);
        Time.timeScale = 1f;


        float savedHighScore = PlayerPrefs.GetFloat("HighScore", 0);
        highScoreText.text = savedHighScore.ToString("0");

    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
    }

    // Update is called once per frame
    void Update()
    {
        SpeedUI();
        DistanceUI();
        ScoreUI();
        
    }
    void DistanceUI()
    {
        distance = carController.transform.position.z / 1000f;
        distanceText.text = distance.ToString("0.00"+"Km");

    }

    void SpeedUI()
    {
        speed = carController.CarSpeed();
        SpeedText.text = speed.ToString("0" + "Km/Hr");
    }

    void ScoreUI()
    {
        score = carController.transform.position.z * 3;
        scoreText.text = score.ToString("0");

        // Check if we beat the record!
        if (score > PlayerPrefs.GetFloat("HighScore", 0))
        {
            PlayerPrefs.SetFloat("HighScore", score);
            highScoreText.text = score.ToString("0");
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        speedIcon.SetActive(false);
        distanceIcon.SetActive(false);
        scoreIcon.SetActive(false);
        totalScoreText.text = score.ToString("0");
        totalDistanceText.text = distance.ToString("0.00" + "Km");
        maximumSpeedText.text = speed.ToString("0" + "Km/Hr");
    }

    public void TryAgain()
    {
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void GarageButton()
    {
        SceneManager.LoadScene("Garage");
    }
}
