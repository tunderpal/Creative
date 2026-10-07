using Unity.VisualScripting;
using UnityEngine;

public class characterMovement : MonoBehaviour
{
    [Header("Floats")]
    public float speed;
    public float jumpForce;
    public float checkRadius = 0.2f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public float coyoteTime = 0.1f;
    private float coyoteTimeCounter;
    public float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;

    [Header("Bools")]
    private bool isGround;
    private bool isTop;
    private bool isLeft;
    private bool isRight;

    [Header("Transforms")]
    public Transform groundCheck;
    public Transform topCheck;
    public Transform leftCheck;
    public Transform rightCheck;

    [Header("Rigidbodys")]
    private Rigidbody2D rb;

    [Header("Layermasks")]
    public LayerMask groundLayer;

    [Header("Calls")]
    crouchScript crouchCall;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        crouchCall = GameObject.Find("Player").GetComponent<crouchScript>(); 
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        // Coyote Time
        if (isGround)
            coyoteTimeCounter = coyoteTime;
        else
            coyoteTimeCounter -= Time.deltaTime;

        // Jump Buffer Input
        if (Input.GetButtonDown("Jump"))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // Jump Execution (Coyote + Buffer Combined)
        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            coyoteTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }

        // Variable Jump Height
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            if (isGround || isTop)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            }
        }

        // Better Gravity
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        if (isGround)
        {
            crouchCall.canCrouch = false;

        }
        else if (isTop)
        { 
            crouchCall.canCrouch = false;
        }
        else if (isLeft)
        {
            crouchCall.canCrouch = true;

        }
        else if (isRight)
        {
            crouchCall.canCrouch = true;
        }
        else
        {
            crouchCall.canCrouch = false;
            coyoteTimeCounter -= Time.deltaTime;

        }

    }

    void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log("GameObject collided with " + col.name);
    }

    private void FixedUpdate()
    {
        isGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        isTop = Physics2D.OverlapCircle(topCheck.position, checkRadius, groundLayer);
        isLeft = Physics2D.OverlapCircle(leftCheck.position, checkRadius, groundLayer);
        isRight = Physics2D.OverlapCircle(rightCheck.position, checkRadius, groundLayer);
    }
}
