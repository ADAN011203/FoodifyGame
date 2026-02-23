using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs; // arrastrar prefabs desde Inspector
    public float spawnInterval = 2.5f;
    private float timer;


    void Update()
    {
        if (!GameManager.Instance.isGameRunning) return;


        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0;
            spawnInterval = Mathf.Max(1f, spawnInterval - 0.05f);
        }
    }


    void SpawnObstacle()
    {
        int idx = Random.Range(0, obstaclePrefabs.Length);
        Instantiate(obstaclePrefabs[idx], transform.position, Quaternion.identity);
    }
}
