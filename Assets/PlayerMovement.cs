using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float turnSpeed = 2f;

    private Vector3 targetVelocity;
    private bool isJumping = false;
    private Transform groundCheck;

    public void Move(Vector2 direction)
    {
        // Calculate the target velocity
        targetVelocity = new Vector3(direction.x * moveSpeed, 0f, direction.y * moveSpeed);
    }

    public void Jump()
    {
        // Check if the ground is beneath the player
        if (Physics2D.OverlapCircle(groundCheck.position, 0.1f))
        {
            // Apply a force upward to make the player jump
            GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            isJumping = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // If the player is jumping, apply a force upward to keep them in the air
        if (isJumping)
        {
            GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
        else
        {
            // Move the player based on user input
            if (Input.GetButtonDown("Horizontal") && !isJumping)
            {
                Move(Vector2.right);
            }
            if (Input.GetButtonDown("Horizontal") && !isJumping)
            {
                Move(Vector2.left);
            }
            if (Input.GetButtonDown("Vertical") && !isJumping)
            {
                Move(Vector2.up);
            }
            if (Input.GetButtonDown("Vertical") && !isJumping)
            {
                Move(Vector2.down);
            }
        }
    }
}
