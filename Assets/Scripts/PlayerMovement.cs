using System;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed= 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private PlayerHealth playerHealth;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
    }
    void Update()
    {
        float moveX = 
        Input.GetAxisRaw("Horizontal");
        float moveY = 
        Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;
    }
    void FixedUpdate()
    {
        if (GetComponent<PlayerHealth>().health <= 0)
         return;
        Vector2 newPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, -8f, 8f);
        newPosition.y = Mathf.Clamp(newPosition.y, -4f, 4f);
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}