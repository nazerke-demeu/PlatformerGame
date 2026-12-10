using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSession
{
    public static int currentLevel = 0;
    public static int levelCount = 3;
    public static int runScore = 0;
    public static float timeLimit = 0f;

    public static void StartLevel(int index)
    {
        runScore = 0;
        LoadLevel(index);
    }

    static void LoadLevel(int index)
    {
        if (Ads.I != null) Ads.I.HideBanner();   // в уровне баннера нет
        currentLevel = index;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public static void CompleteLevel()
    {
        Collector c = Object.FindFirstObjectByType<Collector>();
        Health h = Object.FindFirstObjectByType<Health>();
        if (c != null && h != null)
            runScore += c.coins * h.stats.scorePerCoin;

        SaveData d = SaveSystem.Data;
        int nextNumber = currentLevel + 2;
        if (nextNumber <= levelCount)
            SaveSystem.Unlock(nextNumber);
        if (runScore > d.bestScore)
            d.bestScore = runScore;
        SaveSystem.Save();

        // естественная пауза между уровнями; сама проверяет "не чаще 1 раза в 3 минуты"
        if (Ads.I != null) Ads.I.ShowInterstitialIfAllowed();

        int next = currentLevel + 1;
        if (next < levelCount)
        {
            LoadLevel(next);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Win");
        }
    }
}