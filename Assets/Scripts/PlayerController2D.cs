using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls player horizontal movement, jumping, sprite direction and interaction.
/// Features robust BoxCast ground detection, coyote time, and jump buffering per GDD specifications.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 5.5f;
    [SerializeField] private float acceleration = 25.0f;
    [SerializeField] private float deceleration = 30.0f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private float maxFallSpeed = -12.0f;
    [SerializeField] private float jumpCutMultiplier = 0.65f;
    [SerializeField] private float coyoteTimeDuration = 0.15f;
    [SerializeField] private float jumpBufferDuration = 0.15f;
    [SerializeField] private float fallDeathThreshold = -12.0f;

    [Header("Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite runSprite;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private Sprite fallSprite;
    [SerializeField] private Sprite hitSprite;

    private Rigidbody2D body;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;

    private bool isGrounded;
    private bool controlsLocked = false;
    private float coyoteTimer = 0f;
    private float jumpBufferTimer = 0f;
    private float hitTimer = 0f;
    private float moveInputX = 0f;
    private float interactCooldownTimer = 0f;

    public float MaxSpeed { get => maxSpeed; set => maxSpeed = value; }
    public float JumpForce { get => jumpForce; set => jumpForce = value; }
    public bool IsGrounded => isGrounded;
    public bool ControlsLocked
    {
        get => controlsLocked;
        set
        {
            controlsLocked = value;
            if (controlsLocked)
            {
                moveInputX = 0f;
                if (body != null)
                {
                    body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                }
            }
        }
    }

    private void Awake()
    {
        EnsureComponents();
        if (body != null)
        {
            body.freezeRotation = true;
            if (body.gravityScale <= 0.01f)
            {
                body.gravityScale = 1.8f;
            }
        }
    }

    private void EnsureComponents()
    {
        if (body == null) body = GetComponent<Rigidbody2D>();
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        EnsureComponents();

        if (GameManager.Instance != null && GameManager.Instance.State != GamePlayState.Playing)
        {
            if (body != null) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        CheckGrounded();
        ReadInputs();
        ProcessJump();
        CheckFallDeath();
        UpdateVisuals();
    }

    private void FixedUpdate()
    {
        EnsureComponents();

        if (GameManager.Instance != null && GameManager.Instance.State != GamePlayState.Playing)
            return;

        HandleMovement();
    }

    private void ReadInputs()
    {
        if (interactCooldownTimer > 0f)
        {
            interactCooldownTimer -= Time.deltaTime;
        }

        if (controlsLocked)
        {
            moveInputX = 0f;
            return;
        }

        moveInputX = 0f;
        bool jumpPressedThisFrame = false;
        bool jumpReleasedThisFrame = false;
        bool interactPressedThisFrame = false;

        // Input System: Keyboard
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInputX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInputX += 1f;

            if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                jumpPressedThisFrame = true;

            if (kb.spaceKey.wasReleasedThisFrame || kb.wKey.wasReleasedThisFrame || kb.upArrowKey.wasReleasedThisFrame)
                jumpReleasedThisFrame = true;

            if (kb.eKey.wasPressedThisFrame)
                interactPressedThisFrame = true;
        }

        // Input System: Gamepad
        var pad = Gamepad.current;
        if (pad != null)
        {
            float stickX = pad.leftStick.x.ReadValue();
            if (Mathf.Abs(stickX) > 0.2f) moveInputX += Mathf.Sign(stickX);
            if (pad.dpad.left.isPressed) moveInputX -= 1f;
            if (pad.dpad.right.isPressed) moveInputX += 1f;

            if (pad.buttonSouth.wasPressedThisFrame || pad.dpad.up.wasPressedThisFrame)
                jumpPressedThisFrame = true;

            if (pad.buttonSouth.wasReleasedThisFrame || pad.dpad.up.wasReleasedThisFrame)
                jumpReleasedThisFrame = true;

            if (pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame)
                interactPressedThisFrame = true;
        }

        moveInputX = Mathf.Clamp(moveInputX, -1f, 1f);

        // Jump buffer timer
        if (jumpPressedThisFrame)
        {
            jumpBufferTimer = jumpBufferDuration;
        }
        else if (jumpBufferTimer > 0f)
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        // Variable jump cut (holding space jumps higher)
        if (jumpReleasedThisFrame && body != null && body.linearVelocity.y > 0.5f)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * jumpCutMultiplier);
        }

        // Interaction with 0.5s cooldown per GDD
        if (interactPressedThisFrame && interactCooldownTimer <= 0f)
        {
            interactCooldownTimer = 0.5f;
            WallButton.TryInteractNearest(transform.position, 1.2f);
        }
    }

    public void CheckGrounded()
    {
        if (boxCollider == null)
        {
            isGrounded = false;
            return;
        }

        // BoxCast down from the bottom edge of the player's collider in world space
        Vector2 boxCenter = new Vector2(boxCollider.bounds.center.x, boxCollider.bounds.min.y + 0.04f);
        Vector2 boxSize = new Vector2(boxCollider.bounds.size.x * 0.90f, 0.06f);
        float castDist = 0.12f;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(boxCenter, boxSize, 0f, Vector2.down, castDist);
        bool foundGround = false;

        foreach (var hit in hits)
        {
            if (hit.collider != null && hit.collider != boxCollider && !hit.collider.isTrigger)
            {
                if (hit.collider.usedByEffector && body != null && body.linearVelocity.y > 0.1f)
                    continue;

                if (hit.normal.y > 0.35f)
                {
                    foundGround = true;
                    break;
                }
            }
        }

        isGrounded = foundGround;

        if (isGrounded)
        {
            coyoteTimer = coyoteTimeDuration;
        }
        else if (coyoteTimer > 0f)
        {
            coyoteTimer -= Time.deltaTime;
        }
    }

    private void ProcessJump()
    {
        if (controlsLocked) return;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            DoJump();
        }
    }

    public void DoJump()
    {
        if (body == null) return;
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isGrounded = false;
        SoundManager.Instance?.PlayJump();
    }

    private void HandleMovement()
    {
        if (body == null) return;

        float targetVx = moveInputX * maxSpeed;
        float currentVx = body.linearVelocity.x;

        float rate = Mathf.Abs(moveInputX) > 0.01f ? acceleration : deceleration;
        float newVx = Mathf.MoveTowards(currentVx, targetVx, rate * Time.fixedDeltaTime);

        // Terminal fall velocity clamp (-12 u/s per GDD 2.1)
        float clampedVy = Mathf.Max(body.linearVelocity.y, maxFallSpeed);
        body.linearVelocity = new Vector2(newVx, clampedVy);

        if (Mathf.Abs(moveInputX) > 0.01f && spriteRenderer != null)
        {
            spriteRenderer.flipX = moveInputX < 0f;
        }
    }

    private void CheckFallDeath()
    {
        if (transform.position.y < fallDeathThreshold)
        {
            PlayerHealth.Instance?.TakeDamage(true);
        }
    }

    public void TriggerHit()
    {
        hitTimer = 0.4f;
    }

    private void UpdateVisuals()
    {
        if (spriteRenderer == null) return;

        if (hitTimer > 0f)
        {
            hitTimer -= Time.deltaTime;
            if (hitSprite != null) spriteRenderer.sprite = hitSprite;
            return;
        }

        if (body != null && !isGrounded)
        {
            if (body.linearVelocity.y > 0.5f && jumpSprite != null)
            {
                spriteRenderer.sprite = jumpSprite;
            }
            else if (body.linearVelocity.y < -0.5f && fallSprite != null)
            {
                spriteRenderer.sprite = fallSprite;
            }
            return;
        }

        if (body != null && Mathf.Abs(body.linearVelocity.x) > 0.2f && runSprite != null)
        {
            spriteRenderer.sprite = runSprite;
        }
        else if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    public void SetGravity(float gravityScale)
    {
        EnsureComponents();
        if (body != null)
        {
            body.gravityScale = gravityScale;
        }
    }
}
