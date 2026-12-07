using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Switch : MonoBehaviour
{
    [SerializeField] DeathBox redLaser;
    [SerializeField] private Color onColour;
    [SerializeField] private Color offColour;
    [SerializeField] GameObject switchParent;
    int switchRotateValue = 180;
    bool isPressed = false;
    Renderer objectRederer;

    private PlayerMove player;


    // Start is called before the first frame update
    void Start()
    {
        redLaser.gameObject.SetActive(true);
        objectRederer = gameObject.GetComponent<Renderer>();
        objectRederer.material.color = onColour;
        player = FindObjectOfType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider col)
    {
        // 
        if (col.gameObject == player.gameObject)
        {

            if (isPressed)
            {
                isPressed = false;
                redLaser.gameObject.SetActive(true);
                objectRederer.material.color = onColour;
                switchParent.transform.Rotate(0, switchRotateValue, 0);
            }
            else
            {
                isPressed = true;
                redLaser.gameObject.SetActive(false);
                objectRederer.material.color = offColour;
                switchParent.transform.Rotate(0, switchRotateValue, 0);

            }
        }
    }
}
