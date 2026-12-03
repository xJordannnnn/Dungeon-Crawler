using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    //Maximum health and armour a player can have.
    [Min(1)]
    public int maxHealth = 5;
    [Min(0)]
    public int maxArmour = 3;

    //Current player health and armour
    //Other scripts can read these values but cannot change them
    public int currentHealth {get; private set; }
    public int currentArmour {get; private set; }

    public event Action OnHealthChanged;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentArmour = 0;
    }

    //Removes armour first. If the player does not have armour it removes health.
    public void TakeDamage()
    {
        if (currentHealth <= 0) return;

        if (currentArmour > 0)
        {
            currentArmour--;

            Debug.Log($"Armour remaining: {currentArmour}");
        }
        else
        {
            currentHealth--;

            Debug.Log($"Health remaining: {currentHealth}");
        }

        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //Restores one heart without exceeding maximum health
    public void Heal()
    {
        if (currentHealth <=0 || currentHealth >= maxHealth) return;

        currentHealth++;

        OnHealthChanged?.Invoke();

        Debug.Log($"Health restored: {currentHealth}");
    }

    //Restores one armour point without exceeding maximum armour
    public void AddArmour()
    {
        if (currentHealth <= 0 || currentArmour >= maxArmour) return;

        currentArmour++;

        OnHealthChanged?.Invoke();
    
        Debug.Log($"Armour increased: {currentArmour}");
    }

    //Temporary death handling until a game over system is implemented
    private void Die()
    {
        Debug.Log("Player has died");
    }
}
