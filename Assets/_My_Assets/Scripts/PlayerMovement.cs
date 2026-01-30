using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; // Movement speed
    private Rigidbody rb;
    private Vector3 moveDirection;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Rigidbody component attached to the same GameObject
    }

    // Public method to be called by another script to apply movement
    public void SetMoveDirection(Vector3 direction)
    {
        moveDirection = direction;
    }

    void FixedUpdate()
    {
         if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();
        
        Vector3 velocity = rb.velocity;
        Vector3 targetVelocity = moveDirection * speed;
            rb.velocity = new Vector3(targetVelocity.x, velocity.y, targetVelocity.z);

    } 
}
