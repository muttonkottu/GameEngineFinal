using System;
using Chapter.Singleton;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public readonly int baseEnemyAmount = 12;
    public readonly int maxEnemiesOnScene = 12;
    private readonly int enemyMult = 2;

    public int totalEnemies = 0;
    public int backupEnemies = 0;
    public int enemiesOnScene = 0;
    public int currentWave = 1;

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

        if (totalEnemies <= 0)
        {
            currentWave++;
            totalEnemies = baseEnemyAmount * enemyMult * (currentWave - 1);
            WaveStarted();
        }
    }

    private void WaveStarted()
    {
        enemiesOnScene = totalEnemies;
        backupEnemies = totalEnemies - enemiesOnScene;
        OnWaveStart?.Invoke();
    }
}
