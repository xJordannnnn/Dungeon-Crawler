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
    }
}
