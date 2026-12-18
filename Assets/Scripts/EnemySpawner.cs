using System;
using UnityEngine;
using Random = System.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    
    private void OnEnable()
    {
        GameManager.OnEnemyKilled += OnEnemyKilledMethod;
        GameManager.OnWaveStart += OnGameStartMethod;
    }

    private void OnDisable()
    {
        
    }

    private void OnGameStartMethod()
    {
        print("Wave Started");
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
        GameObject e = Instantiate(enemy);
        e.transform.position = new Vector2(UnityEngine.Random.Range(-6f, 6f), transform.position.y);
    }
}
