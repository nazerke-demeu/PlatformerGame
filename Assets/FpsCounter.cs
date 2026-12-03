using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    public TMP_Text label;
    public int targetFps = 60;
    public float updateEvery = 0.5f;

    float timer;
    int frames;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFps;
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < updateEvery) return;

        label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0;
        timer = 0f;
    }
}