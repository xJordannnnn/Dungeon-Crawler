using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    private bool hasSpawned = false;
    public BossBehaviour Boss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Boss.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasSpawned)
        {
            Boss.gameObject.SetActive(true);
            hasSpawned = true;
        }
    }
}
