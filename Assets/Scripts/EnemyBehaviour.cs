/*
 * Reference
 * Adapted from: "Melee & Ranged Top Down Combat - Unity 2D" by Game Code Library (YouTube)
 * URL: https://youtu.be/-4bsGg7dVFo
 * 
 * Modifications: Added a loot table to the enemy, allowing it to drop items when killed/eliminated.
 */

using System.Collections;
using System.Collections.Generic;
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
    public float attackWarningDuration = 0.5f;
    private SpriteRenderer enemySprite;
    private bool isAttacking = false;
    private bool playerInContact = false;
    public bool canMeleeAttack = true;
    public float health, maxHealth = 3f;
    public float stoppingDistance = 0f;
    public LayerMask sightObstacles;
    private bool Alive = true;
    public List<Loot> lootTable = new List<Loot>();
    public GameObject droppedItemPrefab;

    public PlayerHealth playerHealth;

    //Initialises enemy apatrol timing and health
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        enemySprite = GetComponentInChildren<SpriteRenderer>();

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

        //Prevents the enemy from moving whuiole attacking
        if (target == null || isAttacking)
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

    //Prepares an attack when the enemy is close enough to the player
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canMeleeAttack)
        {
            playerInContact = true;

            if (timer <= 0 && !isAttacking && Alive)
            {
                StartCoroutine(MeleeAttackRoutine());
            }
        }
    }

    //Detects when the player moves away from the enemy
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerInContact = false;
        }
    }

    //Warns the player before the melee attack
    private IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;

        Color originalColour = Color.white;

        if (enemySprite != null)
        {
            originalColour = enemySprite.color;
            enemySprite.color = Color.red;
        }

        //Gives the player time to dodge the attack
        yield return new WaitForSeconds(attackWarningDuration);

        //Only damages the player if they are still touching the enemy
        if (playerInContact && playerHealth != null && Alive)
        {
            playerHealth.TakeDamage();
        }

        //Returns to original colour after atacking
        if (enemySprite != null)
        {
            enemySprite.color = originalColour;
        }

        timer = damageCooldown;
        isAttacking = false;
    }

    //Reduces enemy health and destroys the enemy when the health reaches zero
    public void TakeDamageFromPlayer(float damage)
    {
        if (!Alive || damage <= 0)
        {
            return;
        }

        health -= damage;
        
        if(health <= 0)
        {
            Alive = false;
            LootDrops();
            Destroy(gameObject);
        }
    }

    private void LootDrops()
    {
        if (Alive == false)
        {
            int dropRoll = Random.Range(0, 100);
            Debug.Log("Drop chance roll: " +  dropRoll);
            if (dropRoll <= 15)
            {
                Loot chosenLoot = RollLoot();
                if (chosenLoot != null && droppedItemPrefab != null)
                {
                    GameObject droppedItem = Instantiate(droppedItemPrefab, transform.position + Vector3.down, Quaternion.identity);

                    droppedItem.name = chosenLoot.lootName;

                    ItemPickup pickup = droppedItem.GetComponent<ItemPickup>();

                    if (pickup != null)
                    {
                        pickup.item = chosenLoot;
                    }
                    else
                    {
                        Debug.LogWarning("Dropped item prefab is missing ItemPickup");
                    }

                    Debug.Log($"Dropped item: {droppedItem.name}");
                    SpriteRenderer sr = droppedItem.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sprite = chosenLoot.LootSprite;
                    }
                }
            }
        }
    }

    private Loot RollLoot()
    {
        int totalWeight = 0;
        foreach (Loot item in lootTable)
        {
            totalWeight += item.dropChance;
        }

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        Debug.Log("Roll: " + roll);
        foreach (Loot item in lootTable)
        {
            cumulative += item.dropChance;
            if (roll < cumulative)
            {
                return item;
            }
        }

        return null;
    }
}
