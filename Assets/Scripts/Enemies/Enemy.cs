using System.Collections.Generic;
using UnityEngine;

public sealed class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> ActiveEnemies = new();

    public bool IsAlive => health > 0;

    private Vector3[] path;
    private GameManager gameManager;
    private EnemySpawner spawner;
    private int pathIndex = 1;
    private int health;
    private int reward;
    private int baseDamage;
    private float speed;

    public void Initialize(Vector3[] enemyPath, GameManager manager, EnemySpawner enemySpawner, int health, float speed, int reward, int baseDamage)
    {
        path = enemyPath;
        gameManager = manager;
        spawner = enemySpawner;
        this.health = health;
        this.speed = speed;
        this.reward = reward;
        this.baseDamage = baseDamage;
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive)
        {
            return;
        }

        health -= damage;

        if (health <= 0)
        {
            gameManager.AwardEnemyKill(reward);
            spawner.NotifyEnemyRemoved();
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        ActiveEnemies.Add(this);
    }

    private void OnDisable()
    {
        ActiveEnemies.Remove(this);
    }

    private void Update()
    {
        if (!IsAlive || path == null || pathIndex >= path.Length)
        {
            return;
        }

        Vector3 target = path[pathIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            pathIndex++;

            if (pathIndex >= path.Length)
            {
                gameManager.DamageKeep(baseDamage);
                spawner.NotifyEnemyRemoved();
                Destroy(gameObject);
            }
        }
    }
}

