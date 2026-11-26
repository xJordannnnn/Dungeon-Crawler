using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{

    public float moveSpeed;
    float x_velocity, y_velocity;
    Rigidbody2D rb;
    float patrolTime;
    public bool patrols;
    public Transform target;
    public float withinRange;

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
        float dist = Vector2.Distance(target.position, transform.position);

        if (patrols == true)
            if (patrolTime <= 0f && dist > withinRange)
            {
                rb.transform.Translate(new Vector2(-1f * Time.deltaTime, 0));
            }
            else if (patrolTime > 0f && dist > withinRange)
            {
                rb.transform.Translate(new Vector2(1f * Time.deltaTime, 0));
            }

        
        if (dist <= withinRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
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
