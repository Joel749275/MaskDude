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

    private enum MovementState { idle, running, jumping, falling, doubleJumping }
    private MovementState state = MovementState.idle;

    private int jumpCount = 0;
    private bool didDoubleJump = false;
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource doubleJumpSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        coll = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {

        Debug.Log(IsGrounded());
        horizontalInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        if (IsGrounded())
        {
            jumpCount = 0;
            didDoubleJump = false;
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < 2)
        {
            jumpSound.Play();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Reset vertical velocity for consistent jumps
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
            jumpCount++;
            if (jumpCount == 1)
            {
                didDoubleJump = true;
            }
        }

        Debug.Log(didDoubleJump);
        UpdateAnimationState();
    }

    private void UpdateAnimationState()
    {
        if (!IsGrounded())
        {
            if (didDoubleJump && rb.linearVelocity.y > 0.1f)
            {
                doubleJumpSound.Play();
                state = MovementState.doubleJumping;
            }
            else if (rb.linearVelocity.y > 0.1f)
            {
                state = MovementState.jumping;
            }
            else if (rb.linearVelocity.y < -0.1f)
            {
                state = MovementState.falling;
            }
        }
        else
        {
            if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            {
                state = MovementState.running;
            }
            else
            {
                state = MovementState.idle;
            }
        }

        sprite.flipX = rb.linearVelocity.x < 0;
        anim.SetInteger("state", (int)state);
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
    }
}
