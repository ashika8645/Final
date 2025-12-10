using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 7f;

    [Header("Sound Settings")]
    public float footstepRate = 0.5f;
    public float runStepRate = 0.3f;
    private float nextFootstepTime;

    [Header("Double Jump Settings")]
    public int extraJumpsValue = 1;
    private int extraJumps;

    [Header("Components")]
    public Animator anim;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Wall Check")]
    public float wallCheckDistance = 0.6f;

    // Biến này để PlayerHealth điều khiển khi bị Knockback
    [HideInInspector] public bool canMove = true;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveInput;
    private bool isGrounded;
    private bool isRunning;

    void Start()
    {
        TryGetComponent(out rb);
        TryGetComponent(out col);
        extraJumps = extraJumpsValue;

        // Tự động khử ma sát để không bị dính tường
        PhysicsMaterial2D noFrictionMat = new PhysicsMaterial2D();
        noFrictionMat.friction = 0f;
        noFrictionMat.bounciness = 0f;
        rb.sharedMaterial = noFrictionMat;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        // Nếu đang bị đẩy lùi (Knockback) thì không nhận Input
        if (!canMove) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        float moveDirectionDot = Vector2.Dot(transform.right, new Vector2(moveInput, 0));
        bool isMovingBackwards = moveDirectionDot < 0;
        bool wasRunning = isRunning; // Check previous state

        if (Input.GetKey(KeyCode.LeftShift) && !isMovingBackwards && moveInput != 0)
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }

        // Transition Logic: Reset timer if speeding up to avoid lag
        if (isRunning && !wasRunning)
        {
             if (Time.time < nextFootstepTime)
             {
                 nextFootstepTime = Time.time + runStepRate * 0.5f;
             }
        }

        if (isGrounded && moveInput != 0)
        {
            if (Time.time >= nextFootstepTime)
            {
                if (isRunning)
                {
                    SoundManager.PlaySoundRandom(SoundType.Walk, 0.9f, 1.1f);
                    nextFootstepTime = Time.time + runStepRate;
                }
                else
                {
                    SoundManager.PlaySoundRandom(SoundType.Walk, 0.8f, 1.2f);
                    nextFootstepTime = Time.time + footstepRate;
                }
            }
        }

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                Jump();
            }
            else if (extraJumps > 0)
            {
                Jump();
                extraJumps--;
            }
        }

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (!canMove) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        float xVelocity = moveInput * currentSpeed;

        if (moveInput != 0)
        {
            Vector2 origin = col.bounds.center;
            Vector2 direction = Vector2.right * moveInput;

            RaycastHit2D wallHit = Physics2D.Raycast(origin, direction, wallCheckDistance, groundLayer);

            if (wallHit.collider != null)
            {
                xVelocity = 0;
            }
        }

        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");
    }

    void UpdateAnimation()
    {
        float speed = Mathf.Abs(rb.linearVelocity.x);
        float verticalVelocity = rb.linearVelocity.y;

        anim.SetFloat("Speed", speed);
        anim.SetBool("Grounded", isGrounded);

        if (verticalVelocity > 0.1f)
        {
            anim.SetBool("Falling", false);
        }
        else if (verticalVelocity < -0.1f && !isGrounded)
        {
            anim.SetBool("Falling", true);
        }
        else
        {
            anim.SetBool("Falling", false);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (GetComponent<Collider2D>() != null)
        {
            Gizmos.color = Color.red;
            Vector3 origin = GetComponent<Collider2D>().bounds.center;
            Gizmos.DrawLine(origin, origin + Vector3.right * wallCheckDistance);
            Gizmos.DrawLine(origin, origin + Vector3.left * wallCheckDistance);
        }
    }
}