using System;
using Chapter.Singleton;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public readonly int baseEnemyAmount = 24;
    private readonly int enemiesIncrementPerWave = 2;
    
    private int currentWave = 1;
    private int enemiesLeft = 0;

    private void Start()
    {
        enemiesLeft = baseEnemyAmount;
    }

    public void EnemyKilled()
    {
        enemiesLeft--;

        if (enemiesLeft <= 0)
        {
            currentWave++;
            enemiesLeft = baseEnemyAmount *  enemiesIncrementPerWave * (currentWave - 1); 
        }
    }
}
