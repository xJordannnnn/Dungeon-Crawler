using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    public float moveSpeed;
    private Rigidbody2D rb;
    private float patrolTime;
    public bool patrols;
    public Transform target;
    public float withinRange;
    public float damageCooldown;
    private float timer;
    public float health, maxHealth = 3f;
    public float stoppingDistance = 0f;
    public LayerMask sightObstacles;

    public PlayerHealth playerHealth;

    //Initialises enemy apatrol timing and health
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindWithTag("Player");
        target = player.transform;
        playerHealth = player.GetComponent<PlayerHealth>();

        patrolTime = Random.Range(3f, 4f);
        if (patrols)
        {
            StartCoroutine(EnemyPatrolUpdate());
        }
        health = maxHealth;
    }

    //Handles damage cooldown, patroling and chasing the player
    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }

        if (target == null)
        {
            return;
        }
        
        float dist = Vector2.Distance(target.position, transform.position);

        //Player must be within range and visible
        bool playerDetected = dist <= withinRange && CanSeePlayer();

        //Continues patroling if the player is not detected
        if (patrols && !playerDetected)
        {
            if (patrolTime <= 0f)
            {
                rb.transform.Translate(new Vector2(-1f * Time.deltaTime, 0));
            }
            else
            {
                rb.transform.Translate(new Vector2(1f * Time.deltaTime, 0));
            }
        }

        //Chases the player when detected
        if (playerDetected && dist > stoppingDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        }
    }

    //Checks whether a wall or obstacle blocks the enemies view
    private bool CanSeePlayer()
    {
        Vector2 direction = target.position - transform.position;

        float distance = direction.magnitude;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, distance, sightObstacles);

        return hit.collider == null;
    }

    //Updates the patrol timer to alternate movement direction
    private IEnumerator EnemyPatrolUpdate()
    {
        while (true)
        {
            patrolTime -= 1f * Time.deltaTime;
            yield return null;
            if (patrolTime <= -4f)
                patrolTime = Random.Range(3f, 4f);
        }
    }

    //When the player collides with the enemy calls TakeDamage
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && timer <= 0)
        {
            playerHealth.TakeDamage();
            timer = damageCooldown;
        }
    }

    //Reduces enemy health and destorys the enemy when the health reaches zero
    public void TakeDamageFromPlayer(float damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
