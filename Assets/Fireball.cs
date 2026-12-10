using UnityEngine;

public class Fireball : MonoBehaviour
{
    int damage;

    public void Init(int dmg, float life)
    {
        damage = dmg;
        Pools.ReleaseAfter(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Health h = other.GetComponent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);
            Pools.Release(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Pools.Release(gameObject);
        }
    }
}