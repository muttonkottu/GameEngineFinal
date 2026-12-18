using System;
using System.Collections;
using Chapter.Singleton;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public readonly int baseEnemyAmount = 5;
    public readonly int maxEnemiesOnScene = 5;
    private readonly int enemyMult = 2;

    public int totalEnemies = 0;
    public int backupEnemies = 0;
    public int enemiesOnScene = 0;
    public int currentWave = 1;

    public bool waveEnded = false;

    public static event Action OnEnemyKilled;
    public static event Action OnWaveStart;

    private void Start()
    {
        totalEnemies = baseEnemyAmount;
        WaveStarted();
        currentWave = 1;
    }

    public void EnemyKilled()
    {
        OnEnemyKilled?.Invoke();

        totalEnemies--;

        if (totalEnemies <= 0)
        {
            waveEnded = true;
            StartCoroutine(StartNextWave());
        }
    }

    private IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(2);
        waveEnded = false;
        currentWave++;
        totalEnemies = baseEnemyAmount * enemyMult * (currentWave - 1);
        WaveStarted();
    }
    
    private void WaveStarted()
    {
        enemiesOnScene = totalEnemies;
        backupEnemies = totalEnemies - enemiesOnScene;
        OnWaveStart?.Invoke();
    }
}
