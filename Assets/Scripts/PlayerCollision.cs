using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(
            "COLLISION: " + collision.gameObject.name +
            " | Player: " + transform.position +
            " | Asteroid: " + collision.transform.position
        );

        if (collision.gameObject.GetComponent<AsteroidMovement>() != null)
        {
            playerHealth.TakeDamage();
        }
    }
}