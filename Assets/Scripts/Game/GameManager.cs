using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isGameRunning = false;
    public float gameSpeed = 5f;
    public float speedIncrement = 0.1f;


    void Awake() { Instance = this; }


    void Start() { StartGame(); }


    public void StartGame()
    {
        isGameRunning = true;
        Time.timeScale = 1;
    }


    public void GameOver()
    {
        isGameRunning = false;
        Time.timeScale = 0;
        int score = ScoreManager.Instance.GetScore();
        AuthBridge.ReportScore(score);
    }


    void Update()
    {
        if (isGameRunning)
            gameSpeed += speedIncrement * Time.deltaTime;
    }
}
