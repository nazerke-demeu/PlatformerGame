using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerStats stats;

    [Header("Dust")]
    public Color dustColor = new Color(0.85f, 0.8f, 0.7f);
    public float landDustSpeed = 4f;

    Rigidbody2D rb;
    Collider2D col;
    Animator anim;
    SpriteRenderer sr;
    bool grounded;
    float moveX;
    float lastVelY;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    Vector3 FeetPos()
    {
        return new Vector3(transform.position.x, col.bounds.min.y, 0f);
    }

    void OnMove(InputValue value)
    {
        moveX = value.Get<Vector2>().x;
    }

    void OnJump()
    {
        if (Time.timeScale == 0f) return;

        if (grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
            if (Sfx.I != null) Sfx.I.Play(Sfx.I.jump);
            Fx.Burst(FeetPos(), dustColor, 6);
        }
    }

    void Update()
    {
        lastVelY = rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(moveX * stats.moveSpeed, rb.linearVelocity.y);

        anim.SetFloat("Speed", Mathf.Abs(moveX));
        anim.SetBool("Grounded", grounded);

        if (moveX != 0)
            sr.flipX = moveX < 0;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Ground"))
        {
            grounded = true;
            if (lastVelY < -landDustSpeed)
                Fx.Burst(FeetPos(), dustColor, 8);
        }
    }

    void OnCollisionExit2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Ground")) grounded = false;
    }
}