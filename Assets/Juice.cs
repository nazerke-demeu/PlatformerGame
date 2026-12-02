using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Juice : MonoBehaviour
{
    public static Juice I;
    public static bool On = true;

    [Header("Switch (for the before/after video)")]
    public Volume postVolume;
    public TMP_Text switchLabel;

    [Header("Player hurt")]
    public float hurtShakeTime = 0.2f;
    public float hurtShakeStrength = 0.15f;
    public float hurtStop = 0.05f;

    [Header("Boss hit")]
    public float bossShakeTime = 0.1f;
    public float bossShakeStrength = 0.06f;
    public float bossStop = 0.03f;

    [Header("Boss defeated")]
    public float downShakeTime = 0.4f;
    public float downShakeStrength = 0.3f;

    bool frozen;

    void Awake()
    {
        I = this;
        On = true;
    }

    void OnDisable()
    {
        if (frozen)
        {
            Time.timeScale = 1f;
            frozen = false;
        }
    }

    public static void Hurt()
    {
        if (I != null) I.Do(I.hurtShakeTime, I.hurtShakeStrength, I.hurtStop);
    }

    public static void BossHit()
    {
        if (I != null) I.Do(I.bossShakeTime, I.bossShakeStrength, I.bossStop);
    }

    public static void BossDown()
    {
        if (I != null) I.Do(I.downShakeTime, I.downShakeStrength, 0f);
    }

    void Do(float shakeTime, float shakeStrength, float stop)
    {
        if (!On) return;
        if (CameraFollow.I != null) CameraFollow.I.Shake(shakeTime, shakeStrength);
        if (stop > 0f) Freeze(stop);
    }

    void Freeze(float seconds)
    {
        if (frozen || Time.timeScale == 0f) return;
        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1f;
        frozen = false;
    }

    public void Toggle()
    {
        On = !On;
        if (postVolume != null) postVolume.enabled = On;
        if (switchLabel != null) switchLabel.text = On ? "FX: ON" : "FX: OFF";
    }
}