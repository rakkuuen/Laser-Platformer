using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject flag;
    Renderer flagRederer;
    [SerializeField] private Color startColour;
    [SerializeField] private Color endColour;
    private PlayerMove player;


    // Start is called before the first frame update
    void Start()
    {
        flagRederer = flag.GetComponent<Renderer>();
        flagRederer.material.color = startColour;
        player = FindObjectOfType<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider col)
    {
        if(col.gameObject == player.gameObject)
        {
            GameManager.Instance.Checkpoint(transform);
            flagRederer.material.color = endColour;
        }
    }
}
