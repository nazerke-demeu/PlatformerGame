using UnityEngine;

public class BulletHit : MonoBehaviour
{
    [HideInInspector] public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        BossHealth boss = other.GetComponent<BossHealth>();
        if (boss != null)
        {
            Fx.Burst(transform.position, new Color(1f, 0.75f, 0.25f), 16);
            boss.TakeHit(damage);
            Pools.Release(gameObject);
        }
    }
}