using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform endLocation;
    [SerializeField] private Transform startLocation;
    private PlayerMove player;
    private bool direction = false;

    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }


    void Move()
    {
        if (direction)
        {
            transform.position = Vector3.MoveTowards(transform.position, startLocation.position, speed);

        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, endLocation.position, speed);

        }

    }


    private void OnTriggerEnter(Collider col)
    {
        if(col.gameObject == endLocation.gameObject)
        {
            direction = true;
        }
        else if(col.gameObject == startLocation.gameObject)
        {
            direction = false;
        }


    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject == player.gameObject)
        {
            col.gameObject.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit(Collision col)
    {
        if (col.gameObject == player.gameObject)
        {
            col.gameObject.transform.SetParent(null);
        }
    }
}
