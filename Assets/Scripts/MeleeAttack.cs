using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    public GameObject Melee;
    public GameObject slashVisual;
    bool isAttacking = false;
    float attackDuration = 0.3f;
    float attackTimer = 0f;

    void Start()
    {
        Melee.SetActive(false);
        slashVisual.SetActive(false);
    }
    
    // Update is called once per frame
    void Update()
    {
        checkMeleeTimer();

        if (Input.GetMouseButton(0))
        {
            OnAttack();
            // Debug.Log("Attack button pressed");
        }
    }

    void OnAttack() 
    {
        if (!isAttacking)
        {
            Melee.SetActive(true);
            slashVisual.SetActive(true);
            isAttacking = true;
            // Debug.Log("Sets to true");
        }
    }

    void checkMeleeTimer()
    {
        if (isAttacking)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackDuration)
            {
                // Debug.Log("Checking attack timer with attack duraton");
                attackTimer = 0f;
                isAttacking = false;
                Melee.SetActive(false);
                slashVisual.SetActive(false);
                // Debug.Log("Sets to false");
            }
        }
    }
}
