using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public Image[] heartIcons;
    public Image[] armourIcons;

    //Finds the health component when the UI is created
    private void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning("Health UI could not find playerHealth component");
        }
    }

    //Subscribes to health and armour changes
    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateDisplay;
        }
    }

    //Stops listening when the UI is disabled
    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateDisplay;
        }
    }

    //Displays the starting health and armour
    private void Start()
    {
        UpdateDisplay();
    }

    //Updates icon transparency based on the current values
    private void UpdateDisplay()
    {
        if (playerHealth == null)
        {
            return;
        }

        for (int i = 0; i < heartIcons.Length; i++)
        {
            Color color = heartIcons[i].color;

            if (i < playerHealth.currentHealth)
            {
                color.a = 1f;
            }
            else
            {
                color.a = 0.25f;
            }

            heartIcons[i].color = color;
        }

        for (int i = 0; i < armourIcons.Length; i++)
        {
            Color color = armourIcons[i].color;

            if (i < playerHealth.currentArmour)
            {
                color.a = 1f;
            }
            else
            {
                color.a = 0.25f;
            }

            armourIcons[i].color = color;
        }
    }
}
