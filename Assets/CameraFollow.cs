using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow I;

    public Transform target;
    public Vector2 offset = new Vector2(2f, 1f);
    public float smooth = 6f;

    Vector3 basePos;
    float z;
    float shakeTime, shakeTotal, shakeStrength;

    void Awake()
    {
        I = this;
        z = transform.position.z;
    }

    void Start()
    {
        if (target == null)
            target = GameObject.FindWithTag("Player").transform;

        basePos = Goal();
        transform.position = basePos;
    }

    public void Shake(float time, float strength)
    {
        shakeTime = time;
        shakeTotal = time;
        shakeStrength = strength;
    }

    void LateUpdate()
    {
        if (target == null) return;

        basePos = Vector3.Lerp(basePos, Goal(), smooth * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTime > 0f)
        {
            float k = shakeTime / shakeTotal;
            shake = (Vector3)(Random.insideUnitCircle * shakeStrength * k * k);
            shakeTime -= Time.deltaTime;
        }

        transform.position = basePos + shake;
    }

    Vector3 Goal()
    {
        return new Vector3(target.position.x + offset.x, target.position.y + offset.y, z);
    }
}