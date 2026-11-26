using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    public float moveSpeed;
    public float slideSpeed = 7f;
    float x_velocity, y_velocity;
    Rigidbody2D rb;
    float patrolTime;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        patrolTime= Random.Range(3f, 4f);
        StartCoroutine(EnemyPatrolUpdate());
    }

    // Update is called once per frame
    void Update()
    {
        if (patrolTime <= 0f)
        {
            rb.transform.Translate(new Vector2(-1f * Time.deltaTime, 0));
        }
        else
        {
            rb.transform.Translate(new Vector2(1f * Time.deltaTime, 0));
        }
        
    }

    private IEnumerator EnemyPatrolUpdate()
    {
        while (true)
        {
            patrolTime -= 1f * Time.deltaTime;
            yield return null;
            if (patrolTime <= -4f)
                patrolTime = Random.Range(3f, 4f);
        }
    }
}
