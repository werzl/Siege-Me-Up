using UnityEngine;

public sealed class Tower : MonoBehaviour
{
    public float Range = 3.5f;
    public float FireRate = 1.2f;
    public int Damage = 12;
    public float ProjectileSpeed = 9f;

    private float cooldown;

    private void Update()
    {
        cooldown -= Time.deltaTime;

        if (cooldown > 0f)
        {
            return;
        }

        Enemy target = FindTarget();

        if (target == null)
        {
            return;
        }

        FireAt(target);
        cooldown = 1f / FireRate;
    }

    private Enemy FindTarget()
    {
        Enemy bestTarget = null;
        float bestDistance = float.MaxValue;

        foreach (Enemy enemy in Enemy.ActiveEnemies)
        {
            if (enemy == null || !enemy.IsAlive)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= Range && distance < bestDistance)
            {
                bestTarget = enemy;
                bestDistance = distance;
            }
        }

        return bestTarget;
    }

    private void FireAt(Enemy target)
    {
        GameObject projectileObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectileObject.name = "Tower Projectile";
        projectileObject.transform.position = transform.position + Vector3.up * 0.8f;
        projectileObject.transform.localScale = Vector3.one * 0.22f;
        projectileObject.GetComponent<Renderer>().material.color = Color.yellow;

        Projectile projectile = projectileObject.AddComponent<Projectile>();
        projectile.Initialize(target, Damage, ProjectileSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Range);
    }
}

