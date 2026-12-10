using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        Vector2 newPosition = rb.position + Vector2.down * moveSpeed * Time.fixedDeltaTime;
       if(newPosition.y < -5.5f)
        {
            newPosition.y = 5.5f;
            newPosition.x = Random.Range(-6f, 6f);
        }
        rb.MovePosition(newPosition);
    }
}
