
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Transform groundCheck;

    [Header("DETECCION DEL SUELO")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.15f;

    [Header("DEBUG")]
    [SerializeField] private bool isGrounded;
    [SerializeField] private int jumpsRemaining;
    [SerializeField] private int lastMaxJumps;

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
                "PlayerController2D: PlayerStats o GroundCheck no asignados."
            );

            enabled = false;
            return;
        }

        rb.gravityScale = playerStats.Gravity;

        // Inicializar la capacidad de saltos.
        lastMaxJumps = playerStats.MaxJumps;
        jumpsRemaining = lastMaxJumps;

        CheckGround();
        wasGrounded = isGrounded;
    }

    private void Update()
    {
        if (playerStats == null)
            return;

        // Actualizar gravedad por si un item la modifica.
        rb.gravityScale = playerStats.Gravity;
    }

    private void FixedUpdate()
    {
        if (playerStats == null)
            return;

        CheckGround();
        SynchronizeJumpCapacity();
        ApplyHorizontalMovement();
    }

    // =====================================
    // SINCRONIZAR SALTOS MAXIMOS
    // =====================================

    private void SynchronizeJumpCapacity()
    {
        int currentMaxJumps = playerStats.MaxJumps;

        if (currentMaxJumps > lastMaxJumps)
        {
            // Si aumenta el máximo, agregar la diferencia
            // a los saltos que todavía tiene disponibles.
            int increase = currentMaxJumps - lastMaxJumps;

            jumpsRemaining += increase;

            Debug.Log(
                "AUMENTARON LOS SALTOS DISPONIBLES: +" +
                increase
            );
        }
        else if (currentMaxJumps < lastMaxJumps)
        {
            // Si disminuye el máximo, limitar los disponibles.
            jumpsRemaining = Mathf.Min(
                jumpsRemaining,
                currentMaxJumps
            );
        }

        lastMaxJumps = currentMaxJumps;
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
    // DETECCION DEL SUELO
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

            Debug.Log(
                "SALTOS RECUPERADOS: " + jumpsRemaining
            );
        }

        wasGrounded = isGrounded;
    }

    // =====================================
    // SALTO INSTANTANEO
    // =====================================

    public void Jump()
    {
        if (playerStats == null)
            return;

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
