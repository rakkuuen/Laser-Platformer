using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraControl : MonoBehaviour
{
    private PlayerMove target;
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float cameraRotation = 2.0f;
    

    void Start()
    {
        target = FindObjectOfType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        MoveCamera();
    }
        
    void FixedUpdate()
    {
        
        Vector3 offset = Vector3.Lerp(transform.position, target.transform.position, moveSpeed);
        transform.position = offset;
    }

    void MoveCamera()
    {
        Vector3 rotate = transform.eulerAngles;
        rotate += new Vector3(Input.GetAxis(InputAxes.MouseY) * cameraRotation, Input.GetAxis(InputAxes.MouseX) * cameraRotation,0);
        transform.eulerAngles = rotate; // As the player moves the mouse the camera will rotate around the player
    }
}
