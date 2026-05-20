using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 5f;
    public bool can_move = true;

    private Rigidbody2D rb;
    public Rigidbody2D rgb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!can_move) 
        {
            movement.x = 0;
            movement.y = 0;
            return; 
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement.Normalize();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }
}
