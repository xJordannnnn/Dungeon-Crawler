using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float lifetime = 5f;

    private Vector2 direction;

    //Sets the direction the projectile travels
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    //Destrosy the projectile after its lifetime expires
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    //Moves the projectile in the assigned direction
    private void FixedUpdate()
    {
        transform.position += (Vector3)(direction * moveSpeed * Time.fixedDeltaTime);
    }

    //Damages the player on contact or destroys the projectile when hitting a wall, obstacle or door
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
        else if (collision.CompareTag("Wall") || collision.CompareTag("Obstacle") || collision.CompareTag("Door") || collision.CompareTag("BossExit"))
        {
            Destroy(gameObject);
        }
    }
}
