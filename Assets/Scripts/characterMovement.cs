using Unity.VisualScripting;
using UnityEngine;

public class characterMovement : MonoBehaviour
{
    [Header("Floats")]
    public float speed;

    [Header("Rigidbodys")]
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (yarnHolder.locked == false)
        {
            float moveInput = Input.GetAxis("Horizontal");
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
        
    }
}
