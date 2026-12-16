using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 8f;
    public float climbSpeed = 4f;

    [Header("Chão")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    Animator anim;
    float moveInput, climbInput, defaultGravity;
    bool isGrounded, isOnLadder, isClimbing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        moveInput  = Input.GetAxisRaw("Horizontal");
        climbInput = Input.GetAxisRaw("Vertical");
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (isOnLadder && Mathf.Abs(climbInput) > 0.1f) isClimbing = true;
        if (!isOnLadder) isClimbing = false;

        if (Input.GetButtonDown("Jump") && (isGrounded || isClimbing))
        {
            isClimbing = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (AudioManager.Instance != null)
                AudioManager.Instance.Play(AudioManager.Instance.jump);
        }

        if (moveInput != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * Mathf.Sign(moveInput);
            transform.localScale = s;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveInput));
            anim.SetBool("Grounded", isGrounded);
            anim.SetBool("Climbing", isClimbing);
            anim.SetFloat("VelocityY", rb.linearVelocity.y);
        }
    }

    void FixedUpdate()
    {
        if (isClimbing)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(moveInput * walkSpeed * 0.5f, climbInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder")) isOnLadder = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder")) { isOnLadder = false; isClimbing = false; }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null) Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}