using UnityEngine;

public class characterMovement : MonoBehaviour
{
    [Header("Floats")]
    public float speed;

    public bool isRight;
    public float horizontal;
    yarnHolder yarn;

    [Header("Rigidbodys")]
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        yarn = GameObject.Find("Cherry").GetComponent<yarnHolder>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!yarn.locked)
        {
            horizontal = Input.GetAxisRaw("Horizontal");
            Flip();
        }
    }

    public void FixedUpdate()
    {
        if (!yarn.locked)
        {
            float moveInput = Input.GetAxis("Horizontal");
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
    }

    private void Flip()
    {
        if (isRight && horizontal < 0f || !isRight && horizontal > 0f)
        {
            isRight = !isRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
