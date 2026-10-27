using System;
using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{

    public float moveSpeed;
    public float slideSpeed = 7f;
    float x_velocity, y_velocity;
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float target_movement_x = Input.GetAxisRaw("Horizontal") * moveSpeed;
        float target_movement_y = Input.GetAxisRaw("Vertical") * moveSpeed;

        // 2 lines of code below give it a sliding effect when letting go, similar to how you'd need to slow down to stop (counter strike movement)
        x_velocity = Mathf.Lerp(x_velocity, target_movement_x, slideSpeed * Time.deltaTime);
        y_velocity = Mathf.Lerp(y_velocity, target_movement_y, slideSpeed * Time.deltaTime);

        rb.linearVelocity = new Vector2(x_velocity, y_velocity);

    }
}
