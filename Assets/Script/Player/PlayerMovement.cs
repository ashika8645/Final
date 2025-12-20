using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 7f;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float runCostPerSecond = 15f;
    public float jumpCost = 10f;
    public float staminaRegenRate = 10f;
    public float regenDelay = 1f; 
    private float currentStamina;
    private float lastStaminaUseTime;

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

    [HideInInspector] public bool canMove = true;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveInput;
    private bool isGrounded;
    private bool isRunning;

    // Khởi tạo và thiết lập vật lý không ma sát
    void Start()
    {
        TryGetComponent(out rb);
        TryGetComponent(out col);
        
        currentStamina = maxStamina;
        extraJumps = extraJumpsValue;
        
        UpdateStaminaUI();

        PhysicsMaterial2D noFrictionMat = new PhysicsMaterial2D();
        noFrictionMat.friction = 0f;
        noFrictionMat.bounciness = 0f;
        rb.sharedMaterial = noFrictionMat;
    }

    // Xử lý Input di chuyển, chạy, nhảy
    void Update()
    {
        if (Time.timeScale == 0) return;

        if (!canMove) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        float moveDirectionDot = Vector2.Dot(transform.right, new Vector2(moveInput, 0));
        bool isMovingBackwards = moveDirectionDot < 0;
        bool wasRunning = isRunning; 

        if (Input.GetKey(KeyCode.LeftShift) && !isMovingBackwards && moveInput != 0 && currentStamina > 0)
        {
            isRunning = true;
            ConsumeStamina(runCostPerSecond * Time.deltaTime);
        }
        else
        {
            isRunning = false;
        }

        HandleStaminaRegen();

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
                if (currentStamina >= jumpCost)
                {
                    Jump();
                    ConsumeStamina(jumpCost);
                }
            }
            else if (extraJumps > 0)
            {
                if (currentStamina >= jumpCost)
                {
                    Jump();
                    ConsumeStamina(jumpCost);
                    extraJumps--;
                }
            }
        }

        UpdateAnimation();
    }

    // Xử lý vật lý di chuyển (FixedUpdate)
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

    // Thực hiện động tác nhảy
    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");
    }

    // Tiêu hao thể lực
    void ConsumeStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;
        
        lastStaminaUseTime = Time.time;
        UpdateStaminaUI();
    }

    // Hồi phục thể lực theo thời gian
    void HandleStaminaRegen()
    {
        if (!isRunning && Time.time >= lastStaminaUseTime + regenDelay)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                if (currentStamina > maxStamina) currentStamina = maxStamina;
                UpdateStaminaUI();
            }
        }
    }

    // Cập nhật UI thể lực
    void UpdateStaminaUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateStamina(currentStamina, maxStamina);
        }
    }

    // Cập nhật các biến Animation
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

    // Vẽ Gizmos debug hướng di chuyển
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