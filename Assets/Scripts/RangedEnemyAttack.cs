using System.Collections;
using UnityEngine;

public class RangedEnemyAttack : MonoBehaviour
{
    //Projectile prefab used by this enemy
    public BossProjectile projectilePrefab;

    //Distance an enemy can fire from
    public float attackRange = 9f;

    //Time between projectile attacks
    public float attackInterval = 2.5f;

    //Distance from the enemy the projectile appears
    public float projectileSpawnOffset = 1f;

    private Transform playerTarget;
    
    public LayerMask sightObstacles;

    //Time the player has to dodge before an attack
    public float attackWarningDuration = 0.5f;

    private SpriteRenderer enemySprite;

    private void Start()
    {
        enemySprite = GetComponentInChildren<SpriteRenderer>();

        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerTarget = player.transform;
        }

        StartCoroutine(AttackRoutine());
    }

    //Fires toward the player when they are within attack range
    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);

            if (playerTarget == null || projectilePrefab == null || enemySprite == null)
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, playerTarget.position);

            //Only attack when player is close enough
            if (distance > attackRange)
            {
                continue;
            }

            Vector2 direction = ((Vector2)playerTarget.position - (Vector2)transform.position).normalized;

            //Checks for walls, obstacles and closed doors
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, sightObstacles);

            //Prevents firing when the enemy cannot see the player
            if (hit.collider != null)
            {
                continue;
            }

            //Sotres the original colour of the enemy
            Color originalColour = enemySprite.color;

            //Warns the player before attacking
            enemySprite.color = Color.yellow;

            yield return new WaitForSeconds(attackWarningDuration);

            //Returns enemy to original colour
            enemySprite.color = originalColour;

            if (playerTarget == null)
            {
                continue;
            }

            //Checks whether an obstacle blocks the projectile
            hit = Physics2D.Raycast(transform.position, direction, projectileSpawnOffset, sightObstacles);

            if (hit.collider != null)
            {
                continue;
            }

            Vector2 spawnPosition = (Vector2)transform.position + direction * projectileSpawnOffset;

            BossProjectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

            projectile.SetDirection(direction);
        }
    }
}