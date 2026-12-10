using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public EnemyStats stats;
    public GameObject fireballPrefab;

    float timer;
    bool warned;
    Transform player;
    SpriteRenderer sr;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        timer = stats.cooldownTime;
    }

    void Update()
    {
        sr.flipX = player.position.x > transform.position.x;

        timer -= Time.deltaTime;

        if (!warned && timer <= stats.windupTime)
        {
            warned = true;
            if (Sfx.I != null) Sfx.I.PlayFixed(Sfx.I.enemyWindup);
        }

        if (timer <= 0f)
        {
            Shoot();
            timer = stats.cooldownTime;
            warned = false;
        }
    }

        void Shoot()
    {
        GameObject f = Pools.Get(fireballPrefab, transform.position, Quaternion.identity);
        f.GetComponent<Fireball>().Init(stats.damage, stats.projectileLifetime);
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        f.GetComponent<Rigidbody2D>().linearVelocity = dir * stats.projectileSpeed;
    }
}