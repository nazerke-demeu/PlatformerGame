using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    public EnemyStats stats;
    public TMP_Text hpText;

    int hp;

    void Start()
    {
        hp = stats.maxHp;
        UpdateText();
    }

            public void TakeHit(int amount)
    {
        hp -= amount;
        UpdateText();

        HitFlash f = GetComponent<HitFlash>();
        if (f != null) f.Flash();

        if (hp <= 0)
        {
            Fx.Burst(transform.position, new Color(1f, 0.6f, 0.2f), 45);
            Juice.BossDown();
            GetComponent<Collider2D>().enabled = false;
            GetComponent<BossAttack>().enabled = false;
            Invoke(nameof(Win), stats.defeatDelay);
        }
        else
        {
            Juice.BossHit();
        }
    }

       void Win()
    {
        GameSession.CompleteLevel();
    }

    void UpdateText()
    {
        hpText.text = "BOSS HP: " + Mathf.Max(hp, 0);
    }
}