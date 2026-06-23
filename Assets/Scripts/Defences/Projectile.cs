using UnityEngine;

public sealed class Projectile : MonoBehaviour
{
    private Enemy target;
    private int damage;
    private float speed;

    public void Initialize(Enemy enemyTarget, int projectileDamage, float projectileSpeed)
    {
        target = enemyTarget;
        damage = projectileDamage;
        speed = projectileSpeed;
    }

    private void Update()
    {
        if (target == null || !target.IsAlive)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.transform.position) < 0.2f)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}

