using UnityEngine;
using UnityEngine.SceneManagement;

// Экран смерти: "+1 жизнь (реклама)", "Заново", "Меню".
public class DeathScreen : MonoBehaviour
{
    public static DeathScreen I;

    public GameObject panel;             // затемнённая панель с кнопками
    public GameObject extraLifeButton;   // кнопка "+1 жизнь (реклама)"

    Health health;
    bool reviveUsed;   // одна жизнь за рекламу на попытку уровня

    void Awake()
    {
        I = this;
        panel.SetActive(false);
    }

    public void Show(Health h)
    {
        health = h;
        extraLifeButton.SetActive(!reviveUsed && AdReady());   // кнопка видна, только если реклама загружена
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    bool AdReady()
    {
#if UNITY_EDITOR
        return true;   // в редакторе рекламы нет: кнопка нужна, чтобы проверить логику
#else
        return Ads.I != null && Ads.I.RewardReady;
#endif
    }

    // Кнопка "+1 жизнь (реклама)"
    public void OnExtraLife()
    {
#if UNITY_EDITOR
        GiveLife();
#else
        if (Ads.I != null) Ads.I.ShowRewarded(GiveLife);   // GiveLife вызовется ТОЛЬКО после полного просмотра
#endif
    }

    void GiveLife()
    {
        reviveUsed = true;
        panel.SetActive(false);
        Time.timeScale = 1f;
        health.Revive();
    }

    // Кнопка "Заново"
    public void OnRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Кнопка "Меню"
    public void OnMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}