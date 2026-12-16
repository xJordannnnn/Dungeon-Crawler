/*
 * Reference
 * Adapted from: "Melee & Ranged Top Down Combat - Unity 2D" by Game Code Library (YouTube)
 * URL: https://youtu.be/-4bsGg7dVFo
 * 
 * Modifications: Adjusted to fit the usage of the game objects, including the enemies and the bosses. Added functionality to allow the player to damage the boss with melee attacks.
 */

using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    public float damage = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyBehaviour enemy = collision.GetComponent<EnemyBehaviour>();
        if(enemy != null)
        {
            enemy.TakeDamageFromPlayer(damage);
            Debug.Log("Damage dealt to enemy");
            Debug.Log($"Enemy health: {enemy.health}");
        }

        //ADDED BY JORDAN
        //Allows player melee attacks to damage the boss
        BossBehaviour boss = collision.GetComponent<BossBehaviour>();

        if (boss != null)
        {
            boss.TakeDamageFromPlayer(damage);
            Debug.Log("Damage dealth to boss");
        }
    }
}
