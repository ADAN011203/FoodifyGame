using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private int score = 0;
    private float timeElapsed = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (GameManager.Instance.isGameRunning)
        {
            timeElapsed += Time.deltaTime;
            score = Mathf.FloorToInt(timeElapsed * 10);
        }
    }

    public int GetScore()
    {
        return score;
    }

    public void ResetScore()
    {
        score = 0;
        timeElapsed = 0f;
    }
}