using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    private bool hasSpawned = false;
    public BossBehaviour Boss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Boss.gameObject.SetActive(false);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && hasSpawned == false)
        {
            Boss.gameObject.SetActive(true);
            hasSpawned = true;
        }
    }
}
