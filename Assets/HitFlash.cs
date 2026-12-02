using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    public float holdTime = 0.08f;
    public float fadeSpeed = 20f;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    SpriteRenderer sr;
    MaterialPropertyBlock block;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!Juice.On) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        Set(1f);
        yield return new WaitForSeconds(holdTime);
        for (float a = 1f; a > 0f; a -= Time.deltaTime * fadeSpeed)
        {
            Set(a);
            yield return null;
        }
        Set(0f);
    }

    void Set(float v)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(FlashId, v);
        sr.SetPropertyBlock(block);
    }
}