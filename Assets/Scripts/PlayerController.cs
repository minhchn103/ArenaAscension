using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;

    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveInput;

    private bool isGrounded;
    private bool isDashing;

    private PlayerStamina stamina;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        stamina = GetComponent<PlayerStamina>();
    }

    void Update()
    {
        if (GameManager.GameEnded)
        {
            return;
        }

        moveInput = 0;

        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1;
        }

        if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1;
        }

        anim.SetFloat("Speed", Mathf.Abs(moveInput));

        // Flip
        if (moveInput > 0)
        {
            transform.localScale =
                new Vector3(3, 3, 3);
        }

        if (moveInput < 0)
        {
            transform.localScale =
                new Vector3(-3, 3, 3);
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.W)
            && isGrounded)
        {
            rb.linearVelocity =
                new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );
        }

        // Attack
        if (Input.GetKeyDown(KeyCode.J))
        {
            anim.SetTrigger("Attack");
        }

        // Dash
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Dash();
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
            return;

        rb.linearVelocity =
            new Vector2(
                moveInput * moveSpeed,
                rb.linearVelocity.y
            );
    }

    void Dash()
    {
        if (isDashing)
            return;

        if (!stamina.UseStamina(20))
            return;

        StartCoroutine(DashCoroutine());
    }

    IEnumerator DashCoroutine()
    {
        isDashing = true;

        float dashDirection =
            Mathf.Sign(transform.localScale.x);

        rb.linearVelocity =
            new Vector2(
                dashDirection * dashSpeed,
                rb.linearVelocity.y
            );

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
    }

    private void OnCollisionStay2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}