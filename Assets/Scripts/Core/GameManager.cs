using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    public int StartingGold = 150;
    public int StartingKeepHealth = 20;
    public int TowerCost = 50;
    public int MaxWaves = 3;

    public int Gold { get; private set; }
    public int KeepHealth { get; private set; }
    public int CurrentWave { get; private set; }
    public bool HasStarted { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool HasWon { get; private set; }

    private EnemySpawner spawner;

    private void Awake()
    {
        Gold = StartingGold;
        KeepHealth = StartingKeepHealth;
    }

    public void RegisterSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    public bool TrySpendGold(int amount)
    {
        if (IsGameOver || Gold < amount)
        {
            return false;
        }

        Gold -= amount;
        return true;
    }

    public void StartNextWave()
    {
        if (spawner == null || IsGameOver || spawner.IsWaveActive)
        {
            return;
        }

        HasStarted = true;
        CurrentWave++;
        spawner.StartWave(CurrentWave);
    }

    public void AwardEnemyKill(int reward)
    {
        Gold += reward;
    }

    public void DamageKeep(int damage)
    {
        KeepHealth = Mathf.Max(0, KeepHealth - damage);

        if (KeepHealth == 0)
        {
            IsGameOver = true;
            HasWon = false;
        }
    }

    public void CompleteWave()
    {
        if (IsGameOver)
        {
            return;
        }

        Gold += 25;

        if (CurrentWave >= MaxWaves)
        {
            IsGameOver = true;
            HasWon = true;
        }
    }

    private void OnGUI()
    {
        const int width = 420;
        GUILayout.BeginArea(new Rect(16f, 16f, width, 220f), GUI.skin.box);
        GUILayout.Label("Siege Me Up - Stage 1 Prototype");
        GUILayout.Label($"Keep: {KeepHealth}/{StartingKeepHealth}");
        GUILayout.Label($"Gold: {Gold}");
        GUILayout.Label($"Wave: {CurrentWave}/{MaxWaves}");
        GUILayout.Label($"Tower cost: {TowerCost}");

        if (!IsGameOver && spawner != null && !spawner.IsWaveActive)
        {
            if (GUILayout.Button("Start Next Wave (Space)"))
            {
                StartNextWave();
            }
        }

        if (!HasStarted)
        {
            GUILayout.Label("Click blue build spots to place towers.");
        }

        if (IsGameOver)
        {
            GUILayout.Label(HasWon ? "Victory: the keep survived." : "Defeat: the keep fell.");
        }

        GUILayout.EndArea();
    }
}

