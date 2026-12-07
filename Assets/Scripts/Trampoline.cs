using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] private float trampolineJump = 20.0f;
    private PlayerMove player;
    void Start()
    {
        player = FindObjectOfType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collision)
    {
        Rigidbody rigidBody = collision.gameObject.GetComponent<Rigidbody>();
        if(!player.IsGrounded())
        {
            rigidBody.velocity = new Vector3(rigidBody.velocity.x,0,rigidBody.velocity.z);
            rigidBody.AddForce(Vector3.up*trampolineJump,ForceMode.Impulse);
        }
    }

}
