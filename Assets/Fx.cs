using UnityEngine;

public class Fx : MonoBehaviour
{
    public static Fx I;

    public ParticleSystem sparks;

    void Awake()
    {
        I = this;
    }

    public static void Burst(Vector3 pos, Color color, int count)
    {
        if (!Juice.On) return;
        if (I == null || I.sparks == null) return;

        GameObject go = Pools.Get(I.sparks.gameObject, pos, Quaternion.identity);
        ParticleSystem ps = go.GetComponent<ParticleSystem>();

        ParticleSystem.MainModule main = ps.main;
        main.startColor = color;

        ParticleSystem.EmissionModule em = ps.emission;
        ParticleSystem.Burst b = em.GetBurst(0);
        b.count = (float)count;
        em.SetBurst(0, b);

        ps.Clear();
        ps.Play();
        Pools.ReleaseAfter(go, 2f);
    }
}