using System.Collections;
using UnityEngine;

public sealed class EnemySpawner : MonoBehaviour
{
    public GameManager GameManager;
    public Vector3[] Path;
    public int[] EnemiesPerWave = { 5, 8, 12 };
    public float SpawnInterval = 0.8f;

    public bool IsWaveActive { get; private set; }

    private int livingEnemies;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameManager.StartNextWave();
        }
    }

    public void StartWave(int waveNumber)
    {
        if (IsWaveActive)
        {
            return;
        }

        StartCoroutine(SpawnWave(waveNumber));
    }

    public void NotifyEnemyRemoved()
    {
        livingEnemies = Mathf.Max(0, livingEnemies - 1);

        if (IsWaveActive && livingEnemies == 0)
        {
            IsWaveActive = false;
            GameManager.CompleteWave();
        }
    }

    private IEnumerator SpawnWave(int waveNumber)
    {
        IsWaveActive = true;
        int count = EnemiesPerWave[Mathf.Clamp(waveNumber - 1, 0, EnemiesPerWave.Length - 1)];
        livingEnemies = count;

        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(waveNumber);
            yield return new WaitForSeconds(SpawnInterval);
        }
    }

    private void SpawnEnemy(int waveNumber)
    {
        GameObject enemyObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemyObject.name = $"Enemy Wave {waveNumber}";
        enemyObject.transform.position = Path[0];
        enemyObject.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        enemyObject.GetComponent<Renderer>().material.color = new Color(0.65f, 0.18f, 0.16f);

        Enemy enemy = enemyObject.AddComponent<Enemy>();
        enemy.Initialize(Path, GameManager, this, health: 25 + waveNumber * 10, speed: 2f + waveNumber * 0.25f, reward: 15, baseDamage: 1);
    }
}

