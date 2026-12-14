using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    public float moveSpeed;
    float x_velocity, y_velocity;
    Rigidbody2D rb;
    float patrolTime;
    public bool patrols;
    public Transform target;
    public float withinRange;
    public float damageCooldown;
    public float damageRange;
    float timer;
    public float health, maxHealth = 3f;

    public PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindWithTag("Player");
        target = player.transform;
        playerHealth = player.GetComponent<PlayerHealth>();

        patrolTime = Random.Range(3f, 4f);
        StartCoroutine(EnemyPatrolUpdate());

        float health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        
        float dist = Vector2.Distance(target.position, transform.position);

        //Timing for when it patrols left and right
        if (patrols == true)
            if (patrolTime <= 0f && dist > withinRange)
            {
                rb.transform.Translate(new Vector2(-1f * Time.deltaTime, 0));
            }
            else if (patrolTime > 0f && dist > withinRange)
            {
                rb.transform.Translate(new Vector2(1f * Time.deltaTime, 0));
            }

        //Enemy moves towards player location when close enough
        if (dist <= withinRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
        }
    }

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

    public void TakeDamageFromPlayer(float damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
