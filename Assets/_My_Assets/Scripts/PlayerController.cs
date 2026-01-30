using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerMovement playerMovement; // Reference to the PlayerMovement script
    private float horizontalInput;
    private float verticalInput;

    // Start is called before the first frame update
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>(); // get the movement script
        if (playerMovement == null)
        {
            Debug.LogError("PlayerController Script requires a PlayerMovement script!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Gather input in Update for responsiveness
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        
        Vector3 moveDirection = 
            transform.right * horizontalInput +
            transform.forward * verticalInput;
        playerMovement.SetMoveDirection(moveDirection);
    }
}
