using System.Collections;
using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    //The speed increase and the duration of the potion
    [Min(1f)]
    public float speedMultiplier = 1.5f;
    [Min(0.1f)]
    public float boostDuration = 20f;

    private PlayerLocomotion playerMovement;
    private float originalSpeed;
    private Coroutine activeBoost;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerLocomotion>();
    }

    //Applies a temporary speed boost
    public bool ActivateBoost()
    {
        if (playerMovement == null)
        {
            Debug.LogWarning("SpeedBoost could not find PlayerLocomotion.");
            return false;
        }

        //Refreshes the duration of a boost if it is already active
        if (activeBoost != null)
        {
            StopCoroutine(activeBoost);
        }
        else
        {
            originalSpeed = playerMovement.moveSpeed;
        }

        playerMovement.moveSpeed = originalSpeed * speedMultiplier;
        activeBoost = StartCoroutine(BoostTimer());

        return true;
    }

    //Returns to original movement speed after the duration ends
    private IEnumerator BoostTimer()
    {
        yield return new WaitForSeconds(boostDuration);

        playerMovement.moveSpeed = originalSpeed;
        activeBoost = null;
    }

    //Returns to original movement speed if this component is disabled
    private void OnDisable()
    {
        if (activeBoost != null)
        {
            StopCoroutine(activeBoost);
            activeBoost = null;

            if (playerMovement != null)
            {
                playerMovement.moveSpeed = originalSpeed;
            }
        }
    }
}