
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("REFERENCES")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Transform groundCheck;

    [Header("GROUND DETECTION")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.15f;

    [Header("DEBUG")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private int jumpsRemaining;

    private Rigidbody2D rb;

    private float horizontalInput;

    private bool wasGrounded;
    private bool mustLeaveGroundBeforeNextJump;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        if (playerStats == null || groundCheck == null)
        {
            Debug.LogError(
                "PlayerStats o GroundCheck no asignados."
            );

            enabled = false;
            return;
        }

        rb.gravityScale = playerStats.Gravity;

        jumpsRemaining = playerStats.MaxJumps;

        CheckGround();

        wasGrounded = isGrounded;
    }

    private void Update()
    {
        rb.gravityScale = playerStats.Gravity;
    }

    private void FixedUpdate()
    {
        CheckGround();

        ApplyHorizontalMovement();
    }

    // =====================================
    // CONTROLES HORIZONTALES
    // =====================================

    public void SetHorizontalInput(float direction)
    {
        horizontalInput = Mathf.Clamp(direction, -1f, 1f);
    }

    public void StopHorizontalMovement()
    {
        horizontalInput = 0f;
    }

    // =====================================
    // MOVIMIENTO HORIZONTAL
    // =====================================

    private void ApplyHorizontalMovement()
    {
        float targetSpeed =
            horizontalInput * playerStats.MoveSpeed;

        float movementRate =
            Mathf.Abs(horizontalInput) > 0.01f
            ? playerStats.Acceleration
            : playerStats.Deceleration;

        float newSpeed = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            movementRate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newSpeed,
            rb.linearVelocity.y
        );
    }

    // =====================================
    // DETECCIÓN DEL SUELO
    // =====================================

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (!isGrounded)
        {
            mustLeaveGroundBeforeNextJump = false;
        }

        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = playerStats.MaxJumps;

            mustLeaveGroundBeforeNextJump = false;

            Debug.Log("SALTOS RECUPERADOS: " + jumpsRemaining);
        }

        wasGrounded = isGrounded;
    }

    // =====================================
    // SALTO INSTANTÁNEO
    // =====================================

    public void Jump()
    {
        if (jumpsRemaining <= 0)
            return;

        if (isGrounded && mustLeaveGroundBeforeNextJump)
            return;

        if (isGrounded)
            mustLeaveGroundBeforeNextJump = true;

        jumpsRemaining--;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            playerStats.JumpForce
        );

        Debug.Log(
            "SALTO EJECUTADO. FUERZA: " +
            playerStats.JumpForce +
            " | RESTANTES: " + jumpsRemaining
        );
    }

    // =====================================
    // GROUND CHECK VISUAL
    // =====================================

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
