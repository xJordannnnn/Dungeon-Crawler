using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    //Maximum health and armour a player can have.
    public int maxHealth = 5;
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
        }
        else
        {
            currentHealth--;
        }

        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //Restores one heart without exceeding maximum health
    //Returns true only when healing is successful
    public bool Heal()
    {
        if (currentHealth <=0 || currentHealth >= maxHealth)
        {
            return false;
        }

        currentHealth++;

        OnHealthChanged?.Invoke();

        return true;
    }

    //Restores one armour point without exceeding maximum armour
    public bool AddArmour()
    {
        if (currentHealth <= 0 || currentArmour >= maxArmour)
        {
            return false;
        }

        currentArmour++;

        OnHealthChanged?.Invoke();

        return true;
    }

    //implemented scene to stop the game because the player has died
    private void Die()
    {
        SceneManager.LoadScene("Scenes/DeathScreen");
    }
}
