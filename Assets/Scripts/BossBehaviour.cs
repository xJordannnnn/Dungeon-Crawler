using System.Collections;
using UnityEngine;
using System;

public class BossBehaviour : MonoBehaviour
{
    //Teleport locations are assigned in the unity inspector
    public Transform[] teleportPoints;

    //Time between each teleport
    public float teleportInterval = 5f;

    private Rigidbody2D bossRigidbody;
    private int lastTeleportIndex = -1;

    //Projectile prefab and the player to aim at
    public BossProjectile projectilePrefab;
    private Transform playerTarget;

    //Time between projectile attacks
    public float attackInterval = 3f;

    //Spawns the projectiles outside the boss collider
    public float projectileSpawnOffset = 3f;

    //Settings for the spread projectile attack
    public int spreadProjectileCount = 5;
    public float spreadAngle = 80f;

    //Movement speeds for the projectile attacks
    public float singleProjectileSpeed = 12f;
    public float spreadProjectileSpeed = 8f;

    //Settings for melee attack
    public float meleeRange = 4f;

    //Timings for melee attacks
    public float meleeAttackInterval = 0.75f;
    public float meleeWarningDuration = 0.3f;

    //Obstacles block melee attacks
    public LayerMask meleeObstacles;

    //Time the player has to react before an attack
    public float attackWarningDuration = 0.75f;

    //Visual indicators for incoming attacks
    public GameObject meleeWarning;
    private SpriteRenderer bossSprite;

    //Prevents teleporting during an attack
    private bool isAttacking = false;

    //Boss health is higher than normal enemies
    public float maxHealth = 10f;
    public float currentHealth { get; private set; }

    //Reference to the locked exit door
    public BossExitDoor bossExitDoor;

    //Changes the boss healkth UI when health changes
    public event Action OnHealthChanged;

    private void Awake()
    {
        bossRigidbody = GetComponent<Rigidbody2D>();
        bossSprite = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;

        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerTarget = player.transform;
        }

        if (meleeWarning != null)
        {
            meleeWarning.SetActive(false);
        }
    }

    private void OnEnable()
    {
        StartCoroutine(TeleportRoutine());
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator TeleportRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(teleportInterval);

            //Waits until the boss has finished the attackj
            while (isAttacking)
            {
                yield return null;
            }

            if (teleportPoints == null || teleportPoints.Length == 0)
            {
                continue;
            }

            //Pick a destination, avoiding the previous point
            int index = UnityEngine.Random.Range(0, teleportPoints.Length);

            if (teleportPoints.Length > 1)
            {
                while (index == lastTeleportIndex)
                {
                    index = UnityEngine.Random.Range(0, teleportPoints.Length);
                }
            }

            if (teleportPoints[index] == null)
            {
                continue;
            }

            lastTeleportIndex = index;

            //Move the boss to the selected marker
            bossRigidbody.position = teleportPoints[index].position;
            bossRigidbody.linearVelocity = Vector2.zero;
        }
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            float waitTime = attackInterval;

            if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= meleeRange)
            {
                waitTime = meleeAttackInterval;
            }

            yield return new WaitForSeconds(waitTime);

            if (playerTarget == null || projectilePrefab == null || bossSprite == null)
            {
                continue;
            }

            isAttacking = true;

            float distance = Vector2.Distance(transform.position, playerTarget.position);

            //Calculate the direction from the boss to the player
            Vector2 direction = ((Vector2)playerTarget.position - (Vector2)transform.position).normalized;

            //Stores the original boss colour
            Color originalColour = bossSprite.color;

            //Uses melee when the player is close enough
            if (distance <= meleeRange)
            {
                bossSprite.color = Color.red;

                if (meleeWarning != null)
                {
                    meleeWarning.SetActive(true);
                }

                yield return new WaitForSeconds(meleeWarningDuration);

                MeleeAttack();

                if (meleeWarning != null)
                {
                    meleeWarning.SetActive(false);
                }
            }
            else
            {
                //Randomly selects a projectile attack
                int attackType = UnityEngine.Random.Range(0, 2);

                if (attackType == 0)
                {
                    bossSprite.color = Color.yellow;

                    yield return new WaitForSeconds(attackWarningDuration);

                    SpawnProjectile(direction, singleProjectileSpeed);
                }
                else
                {
                    bossSprite.color = Color.magenta;

                    yield return new WaitForSeconds(attackWarningDuration);

                    SpreadProjectileAttack(direction);
                }
            }

            //Restores the boss colour after attacking
            bossSprite.color = originalColour;

            isAttacking = false;
        }
    }

    //Fires multiple projectiles in a spread pattern
    private void SpreadProjectileAttack(Vector2 direction)
    {
        int projectileCount = Mathf.Max(2, spreadProjectileCount);

        float angleStep = spreadAngle / (projectileCount - 1);

        float startAngle = -spreadAngle / 2f;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 projectileDirection = Quaternion.Euler(0, 0, angle) * direction;

            SpawnProjectile(projectileDirection, spreadProjectileSpeed);
        }
    }

    //Damages player if they are within melee range
    private void MeleeAttack()
    {
        if (playerTarget == null)
        {
            return;
        }

        float distance = Vector2.Distance(transform.position, playerTarget.position);

        if (distance <= meleeRange)
        {
            //Checks if an obstacle is between the boss and player
            RaycastHit2D hit = Physics2D.Linecast(transform.position, playerTarget.position, meleeObstacles);

            if (hit.collider != null)
            {
                return;
            }
            
            PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage();
            }
        }
    }

    //Spawns a projectile in a specific direction
    private void SpawnProjectile(Vector2 direction, float speed)
    {
        Vector2 spawnPosition = (Vector2)transform.position + direction * projectileSpawnOffset;

        BossProjectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

        projectile.moveSpeed = speed;
        projectile.SetDirection(direction);
    }

    public void TakeDamageFromPlayer(float damage)
    {
        if (currentHealth <= 0 || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //Stops the boss attacks and removes it when defeated
    private void Die()
    {
        if (bossExitDoor != null)
        {
            bossExitDoor.UnlockDoor();
        }

        Destroy(gameObject);
    }
}
