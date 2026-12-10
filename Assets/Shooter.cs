using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    public PlayerStats stats;
    public GameObject bulletPrefab;

    Rigidbody2D rb;
    float dir = 1f;
    float testTimer;   // TEMP: для замера Profiler

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            dir = Mathf.Sign(rb.linearVelocity.x);

        // TEMP: зажми T, и игра стреляет 30 раз в секунду (только для Profiler)
        if (Keyboard.current != null && Keyboard.current.tKey.isPressed)
        {
            testTimer -= Time.deltaTime;
            if (testTimer <= 0f)
            {
                testTimer = 1f / 30f;
                OnFire();
            }
        }
    }

    void OnFire()
    {
        if (Time.timeScale == 0f) return;

        if (Sfx.I != null) Sfx.I.Play(Sfx.I.shoot);
        GameObject b = Pools.Get(bulletPrefab, transform.position, Quaternion.identity);
        b.GetComponent<BulletHit>().damage = stats.bulletDamage;
        b.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(dir * stats.bulletSpeed, 0f);
        Pools.ReleaseAfter(b, stats.bulletLifetime);
    }
}