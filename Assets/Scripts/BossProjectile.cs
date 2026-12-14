using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float lifetime =5f;

    private Vector2 direction;

    //Sets the direction when the boss fires the projectile
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3)(direction * moveSpeed * Time.fixedDeltaTime);
    }

    //Damages the player on contact then destroys the projectile
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage();
            }

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Wall") || collision.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
