using System.Collections;
using UnityEngine;

public class BossBehaviour : MonoBehaviour
{
    //Teleport locations are assigned in the unity inspector
    public Transform[] teleportPoints;

    //Time between each teleport
    [Min(0.1f)]
    public float teleportInterval = 5f;

    private Rigidbody2D bossRigidbody;
    private int lastTeleportIndex = -1;

    //Projectile prefab and the player to aim at
    public BossProjectile projectilePrefab;
    private Transform playerTarget;

    //Time between projectile attacks
    [Min(0.1f)]
    public float attackInterval = 3f;

    //Spawns the projectiles outside the boss collider
    public float projectileSpawnOffset = 3f;

    private void Awake()
    {
        bossRigidbody = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerTarget = player.transform;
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

            if (teleportPoints == null || teleportPoints.Length == 0)
            {
                continue;
            }

            //Pick a destination, avoiding the previous point
            int index = Random.Range(0, teleportPoints.Length);

            if (teleportPoints.Length > 1)
            {
                while (index == lastTeleportIndex)
                {
                    index = Random.Range(0, teleportPoints.Length);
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
            yield return new WaitForSeconds(attackInterval);

            if (playerTarget == null || projectilePrefab == null)
            {
                continue;
            }

            //Calculate the direction from the boss to the player
            Vector2 direction = ((Vector2)playerTarget.position - (Vector2)transform.position).normalized;

            //Spawns the projectile outside the boss collider
            Vector2 spawnPosition = (Vector2)transform.position + direction * projectileSpawnOffset;

            BossProjectile projectile = Instantiate (
                projectilePrefab,
                spawnPosition,
                Quaternion.identity
            );

            projectile.SetDirection(direction);
        }
    }
}
