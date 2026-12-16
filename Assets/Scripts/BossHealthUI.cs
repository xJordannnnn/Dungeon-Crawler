using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    public BossBehaviour boss;
    public Slider healthSlider;
    public GameObject healthBarPanel;

    private void OnEnable()
    {
        if (boss != null)
        {
            boss.OnHealthChanged += UpdateHealthBar;
        }
    }

    private void OnDisable()
    {
        if(boss != null)
        {
            boss.OnHealthChanged -= UpdateHealthBar;
        }
    }

    private void Start()
    {
        UpdateHealthBar();
    }

    //Show the health bar only while the boss fight is active
    private void Update()
    {
        if (healthBarPanel == null)
        {
            return;
        }
        
        bool bossActive = boss != null && boss.gameObject.activeInHierarchy && boss.currentHealth > 0;

        if (healthBarPanel.activeSelf != bossActive)
        {
            healthBarPanel.SetActive(bossActive);
        }
    }

    //Updates the slider whenever the boss takes damage
    private void UpdateHealthBar()
    {
        if (boss == null || healthSlider == null)
        {
            return;
        }

        healthSlider.maxValue = boss.maxHealth;
        healthSlider.value = boss.currentHealth;
    }
}
