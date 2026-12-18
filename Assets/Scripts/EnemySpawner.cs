using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameObject enemy;
    
    private void OnEnable()
    {
        GameManager.OnEnemyKilled += OnEnemyKilledMethod;
        GameManager.OnWaveStart += OnGameStartMethod;
    }

    private void OnGameStartMethod()
    {
        for (int i = 0; i < GameManager.Instance.enemiesOnScene + 1; i++)
        {
            SpawnEnemy();
        }
    }
    
    private void OnEnemyKilledMethod()
    {
        if (GameManager.Instance.backupEnemies >= 1)
        {
            SpawnEnemy();
            GameManager.Instance.backupEnemies--;
        }
    }

    private void SpawnEnemy()
    {
        print("enemy spawning");
    }
}
