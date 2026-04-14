using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private float horizontalInput;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpHeight = 7f;
    private Animator anim;

    [SerializeField] private LayerMask groundLayer;
    private BoxCollider2D coll;

    private enum MovementState { idle, running, jumping, falling, doubleJumping, wallSliding }
    private MovementState state = MovementState.idle;

    private int jumpCount = 0;
    private bool didDoubleJump = false;
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource doubleJumpSound;

    [SerializeField] private bool isWallSliding;
    private float wallSlidingSpeed = 2f;

    private bool isWallJumping;
    private float wallJumpingDirection;
    private float wallJumpingTime = 0.2f;
    private float wallJumpingCounter;
    private float wallJumpingDuration = 0.4f;

    [SerializeField] private Vector2 wallJumpingPower = new Vector2(5f, 5f);
    [SerializeField] private float wallJumpXMultiplier = 1.10f;
    [SerializeField] private float wallCheckDistance = 0.1f;

    [SerializeField] private float ceilingCheckDistance = 0.12f;
    [SerializeField, Range(0.4f, 1f)] private float ceilingWidthMultiplier = 0.85f;

    [SerializeField] private float jumpCooldown = 0.06f;
    [SerializeField] private float wallJumpCooldown = 0.3f;
    private float lastJumpTime = -1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        coll = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        if (IsGrounded())
        {
            jumpCount = 0;
            didDoubleJump = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (Time.time - lastJumpTime < jumpCooldown) return;

            if (!IsTouchingCeiling() && jumpCount < 2)
            {
                if (jumpSound) jumpSound.Play();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
                jumpCount++;
                lastJumpTime = Time.time;
                if (jumpCount == 2 && doubleJumpSound) doubleJumpSound.Play();
                if (jumpCount == 1) didDoubleJump = true;
            }
        }

        if (!isWallJumping)
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        if (Mathf.Abs(horizontalInput) > 0.1f)
            SetFacingDirection(Mathf.Sign(horizontalInput));

        WallSlide();
        WallJump();
        UpdateAnimationState();
    }

    private void UpdateAnimationState()
    {
        float vx = rb.linearVelocity.x;
        float vy = rb.linearVelocity.y;

        if (isWallSliding)
        {
            state = MovementState.wallSliding;
        }
        else if (!IsGrounded())
        {
            if (didDoubleJump && vy > 0.1f)
                state = MovementState.doubleJumping;
            else if (vy > 0.1f)
                state = MovementState.jumping;
            else if (vy < -0.1f)
                state = MovementState.falling;
        }
        else
        {
            state = Mathf.Abs(vx) > 0.1f ? MovementState.running : MovementState.idle;
        }

        if (anim) anim.SetInteger("state", (int)state);
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
        return hit.collider != null;
    }

    private bool IsTouchingWall()
    {
        float dir = Mathf.Abs(horizontalInput) > 0.1f ? Mathf.Sign(horizontalInput) : Mathf.Sign(transform.localScale.x);
        RaycastHit2D hit = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.right * dir, wallCheckDistance, groundLayer);
        return hit.collider != null;
    }

    private bool IsTouchingCeiling()
    {
        // Smal box precis ovanför spelaren för att undvika att vägg-kontakter triggar tak-blockeringen
        Vector2 boxCenter = new Vector2(coll.bounds.center.x, coll.bounds.max.y + ceilingCheckDistance * 0.5f);
        Vector2 boxSize = new Vector2(coll.bounds.size.x * ceilingWidthMultiplier, ceilingCheckDistance);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer) != null;
    }

    private void WallSlide()
    {
        if (IsTouchingWall() && !IsGrounded() && horizontalInput != 0f)
        {
            isWallSliding = true;
            // Begränsa fallhastigheten nedåt men låt spelaren röra sig uppåt fritt
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void WallJump()
    {
        if (isWallSliding)
        {
            isWallJumping = false;
            wallJumpingDirection = -Mathf.Sign(transform.localScale.x);
            wallJumpingCounter = wallJumpingTime;
            CancelInvoke(nameof(StopWallJumping));
        }
        else
        {
            wallJumpingCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && wallJumpingCounter > 0f)
        {
            // Cooldown hindrar spelaren från att spamma hopp längs väggen
            if (Time.time - lastJumpTime < wallJumpCooldown) return;

            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpingDirection * wallJumpingPower.x * wallJumpXMultiplier, wallJumpingPower.y);
            wallJumpingCounter = 0f;
            lastJumpTime = Time.time;

            if (Mathf.Sign(transform.localScale.x) != wallJumpingDirection)
                SetFacingDirection(wallJumpingDirection);

            Invoke(nameof(StopWallJumping), wallJumpingDuration);
        }
    }

    private void StopWallJumping()
    {
        isWallJumping = false;
    }

    private void SetFacingDirection(float dir)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (dir >= 0f ? 1f : -1f);
        transform.localScale = scale;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (coll == null) return;
        Gizmos.color = Color.cyan;
        Vector2 boxCenter = new Vector2(coll.bounds.center.x, coll.bounds.max.y + ceilingCheckDistance * 0.5f);
        Vector2 boxSize = new Vector2(coll.bounds.size.x * ceilingWidthMultiplier, ceilingCheckDistance);
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }
#endif
}