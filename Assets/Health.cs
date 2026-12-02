using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public PlayerStats stats;
    public int hp;
    public float flashWindow = 0.15f;

    bool invincible;
    bool dead;
    SpriteRenderer sr;
    HitFlash flash;

    void Awake()
    {
        hp = stats.maxHp;
        sr = GetComponent<SpriteRenderer>();
        flash = GetComponent<HitFlash>();
    }

    void Update()
    {
        if (transform.position.y < stats.fallLimit)
            Die();
    }

    public void TakeDamage(int amount)
    {
        if (invincible || dead) return;

        hp -= amount;
        Fx.Burst(transform.position, new Color(1f, 0.3f, 0.25f), 20);
        if (flash != null) flash.Flash();

        if (hp <= 0)
        {
            Die();
            return;
        }

        if (Sfx.I != null) Sfx.I.PlayHit();
        Juice.Hurt();
        StartCoroutine(Invincibility());
    }

    public void Heal(int amount)
    {
        hp = Mathf.Min(hp + amount, stats.maxHp);
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        yield return new WaitForSeconds(flashWindow);
        for (int i = 0; i < stats.blinkCount; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(stats.blinkInterval);
            sr.enabled = true;
            yield return new WaitForSeconds(stats.blinkInterval);
        }
        invincible = false;
    }

    void Die()
    {
        if (dead) return;
        dead = true;
        StopAllCoroutines();

        float delay = 0f;
        if (Sfx.I != null)
        {
            Sfx.I.PlayFixed(Sfx.I.death);
            delay = Sfx.I.deathDelay;
        }

        GetComponent<PlayerController>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;
        sr.enabled = false;

        Invoke(nameof(Reload), delay);
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}