using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

// Один пул на каждый префаб: пули, огненные шары, искры.
public static class Pools
{
    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools =
        new Dictionary<GameObject, ObjectPool<GameObject>>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        pools.Clear();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Сцена перезагрузилась (смерть, новый уровень): старые объекты уничтожены, пулы строим заново.
    static void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        pools.Clear();
    }

    public static GameObject Get(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        ObjectPool<GameObject> pool;
        if (!pools.TryGetValue(prefab, out pool))
        {
            ObjectPool<GameObject> created = null;
            created = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject go = Object.Instantiate(prefab);
                    go.AddComponent<PooledObject>().pool = created;
                    return go;
                },
                actionOnGet: go => go.SetActive(true),
                actionOnRelease: go =>
                {
                    Rigidbody2D r = go.GetComponent<Rigidbody2D>();
                    if (r != null) r.linearVelocity = Vector2.zero;
                    go.SetActive(false);
                },
                actionOnDestroy: go => { if (go != null && Application.isPlaying) Object.Destroy(go); },
                collectionCheck: false,
                defaultCapacity: 20,
                maxSize: 100);
            pools[prefab] = created;
            pool = created;
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(pos, rot);
        return obj;
    }

    public static void ReleaseAfter(GameObject go, float seconds)
    {
        PooledObject po = go.GetComponent<PooledObject>();
        if (po != null) po.ReleaseAfter(seconds);
    }

    public static void Release(GameObject go)
    {
        PooledObject po = go.GetComponent<PooledObject>();
        if (po != null) po.Release();
        else Object.Destroy(go);
    }
}

// Вешается на объект автоматически: помнит свой пул и таймер возврата.
public class PooledObject : MonoBehaviour
{
    public ObjectPool<GameObject> pool;
    float releaseAt = -1f;

    public void ReleaseAfter(float seconds)
    {
        releaseAt = Time.time + seconds;
    }

    void OnEnable()
    {
        releaseAt = -1f;
    }

    void Update()
    {
        if (releaseAt >= 0f && Time.time >= releaseAt) Release();
    }

    public void Release()
    {
        releaseAt = -1f;
        if (pool != null && gameObject.activeSelf) pool.Release(gameObject);   // защита от двойного Release
    }
}