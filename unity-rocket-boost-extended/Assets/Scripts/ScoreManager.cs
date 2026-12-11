using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Parameters")]
    [SerializeField] private int pointsPerSecondRemaining = 10;
    [SerializeField] private int pointsPerFuelPercentage = 5;
    [SerializeField] private int baseCompletionBonus = 1000;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private float gameStartTime;
    private float levelStartTime;
    private float totalGameTime = 0f;
    private int currentScore;
    private int bestScore;
    private Movement playerMovement;

    public static ScoreManager Instance { get; private set; }

    private void Awake()
    {
        // Simple singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            gameStartTime = Time.time;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindPlayerReferences();
        FindUIReferences();
        levelStartTime = Time.time;

        Debug.Log($"Scene loaded: {scene.name}, Score: {currentScore}, Total Time: {totalGameTime:F1}s");
    }

    private void Start()
    {
        levelStartTime = Time.time;
        gameStartTime = Time.time;
        LoadBestScore();
        FindPlayerReferences();
        FindUIReferences();
    }

    public void ResetLevelTimer()
    {
        float levelTime = Time.time - levelStartTime;
        totalGameTime += levelTime;

        levelStartTime = Time.time;

        Debug.Log($"Level completed in {levelTime:F1}s. Total game time: {totalGameTime:F1}s");
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        UpdateTimeDisplay();
    }

    private void FindPlayerReferences()
    {
        playerMovement = FindObjectOfType<Movement>();
        if (playerMovement != null)
        {
            Debug.Log("Player movement component found.");
        }
        else
        {
            Debug.LogWarning("Player movement component not found!");
        }
    }

    private void FindUIReferences()
    {
        if (scoreText == null)
        {
            GameObject scoreTextObj = GameObject.FindGameObjectWithTag("ScoreText");
            if (scoreTextObj != null) scoreText = scoreTextObj.GetComponent<TextMeshProUGUI>();
        }

        if (timeText == null)
        {
            GameObject timeTextObj = GameObject.FindGameObjectWithTag("TimeText");
            if (timeTextObj != null) timeText = timeTextObj.GetComponent<TextMeshProUGUI>();
        }

        if (bestScoreText == null)
        {
            GameObject bestScoreTextObj = GameObject.FindGameObjectWithTag("BestScoreText");
            if (bestScoreTextObj != null) bestScoreText = bestScoreTextObj.GetComponent<TextMeshProUGUI>();
        }

        Debug.Log($"UI References found: ScoreText: {(scoreText != null)}, TimeText: {(timeText != null)}, BestScoreText: {(bestScoreText != null)}");

        UpdateScoreDisplay();
    }

    private void UpdateTimeDisplay()
    {
        if (timeText != null)
        {
            float currentLevelTime = Time.time - levelStartTime;
            float totalTime = totalGameTime + currentLevelTime;

            TimeSpan timeSpan = TimeSpan.FromSeconds(totalTime);
            timeText.text = $"Time: {timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
        }
    }

    public void CalculateLevelScore()
    {
        float currentLevelTime = Time.time - levelStartTime;
        int timeBonus = Mathf.Max(0, (int)(60 - currentLevelTime) * pointsPerSecondRemaining);

        int fuelBonus = 0;
        playerMovement = FindObjectOfType<Movement>();
        if (playerMovement != null)
        {
            float fuelPercentage = playerMovement.GetFuelPercentage();
            fuelBonus = Mathf.RoundToInt(fuelPercentage * 100 * pointsPerFuelPercentage);
        }
        else
        {
            Debug.LogError("Player movement not found when calculating score!");
        }

        int levelScore = baseCompletionBonus + timeBonus + fuelBonus;

        currentScore += levelScore;

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            SaveBestScore();
        }

        UpdateScoreDisplay();

        Debug.Log($"Level completed! Base: {baseCompletionBonus}, Time Bonus: {timeBonus}, Fuel Bonus: {fuelBonus}, Level Score: {levelScore}, Total Score: {currentScore}");
    }

    private void SaveBestScore()
    {
        PlayerPrefs.SetInt("BestScore", bestScore);
        PlayerPrefs.Save();
    }

    private void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
            Debug.Log($"Score updated: {currentScore}");
        }
        else
        {
            Debug.LogWarning("Score text UI reference is missing!");
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = $"Best: {bestScore}";
        }
        else
        {
            Debug.LogWarning("Best score text UI reference is missing!");
        }
    }

    public void ResetScore()
    {
        currentScore = 0;
        totalGameTime = 0f;
        gameStartTime = Time.time;
        levelStartTime = Time.time;
        UpdateScoreDisplay();
        Debug.Log("Score and time reset");
    }
}