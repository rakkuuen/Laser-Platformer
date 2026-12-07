using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5.0f;
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private float maxSpeed = 15.0f;
    [SerializeField] private float rotationSpeed = 15.0f;
    [SerializeField] private float jumpDetection = 1.0f;
    [SerializeField] private float jumpCooldown = 1.0f;
    [SerializeField] private float maxFallSpeed = 15.0f;
    [SerializeField] private LayerMask layer = 3;
    [SerializeField] private Transform startLocation;
    private float timer;
    private Rigidbody rigidbody;
    private float horizontal;
    private float vertical;
    private bool jump;
    private float brakeRate = 0.8f;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        transform.position = startLocation.position;
    }

    void Update()
    {
        horizontal = Input.GetAxis(InputAxes.Horizontal);
        vertical = Input.GetAxis(InputAxes.Vertical); // gets the inputs of the player
        jump = jump || (Input.GetButtonDown(InputAxes.Jump) && IsGrounded());

    }

    void FixedUpdate()
    {
        MovePlayer();
        if(jump && timer <= 0.0f)
        {
        Jump();
        }
        timer -= Time.deltaTime;
        
    }

    void MovePlayer()
    {
        Vector3 movePlayer = new Vector3(horizontal,0,vertical);
        movePlayer.Normalize();
        bool isPlayerMoving = (movePlayer != Vector3.zero);
        if(isPlayerMoving)
        {
            Rotate(movePlayer);
            rigidbody.AddForce(movePlayer * movementSpeed*Time.fixedDeltaTime);
        }
        else if (IsGrounded())
        {
            Brake();
        }
        MaxVelocity();
    }
    
    void Jump()
    {
        rigidbody.AddForce(transform.up*jumpForce,ForceMode.Impulse);
        jump = false; // this method makes the player jump
        timer = jumpCooldown;
    }

    void Rotate(Vector3 playerMovement)
    {
        Quaternion targetRotation = Quaternion.LookRotation(playerMovement, Vector3.up); //this method rotates the model to face the direction the player is moving in
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

    public bool IsGrounded()
    {
        Vector3 offset = Vector3.up; //this method checks if the player is grounded and is used by the trampoline script
        return Physics.Raycast(transform.position + offset, Vector3.down,jumpDetection,layer);  
    }
    void Brake()
    {
        rigidbody.velocity = rigidbody.velocity * brakeRate;
    }

    void MaxVelocity()
    {
        float tempY = rigidbody.velocity.y;
        rigidbody.velocity = new Vector3(rigidbody.velocity.x,0,rigidbody.velocity.z);
        if(rigidbody.velocity.magnitude >= maxSpeed)
        {
            rigidbody.velocity = rigidbody.velocity.normalized * maxSpeed; //this limits the x and z velocities by the variable maxSpeed
        }
        if (tempY < 0 && Mathf.Abs(tempY) > maxFallSpeed)
        {
            tempY = -maxFallSpeed; //this limits the y velocity by maxFallSpeed
        }
        rigidbody.velocity = new Vector3(rigidbody.velocity.x,tempY,rigidbody.velocity.z);
    }
}
