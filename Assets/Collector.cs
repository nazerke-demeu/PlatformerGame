using TMPro;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public TMP_Text coinText;
    public int coins;

    void Start()
    {
        coinText.text = "Coins: " + coins;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            coins++;
            coinText.text = "Coins: " + coins;
            if (Sfx.I != null) Sfx.I.Play(Sfx.I.coin);
            Fx.Burst(other.transform.position, new Color(1f, 0.85f, 0.2f), 10);
            Destroy(other.gameObject);
        }
    }
}