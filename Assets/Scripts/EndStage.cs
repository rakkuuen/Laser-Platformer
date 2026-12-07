using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndStage : MonoBehaviour
{
    [SerializeField] private GameObject flag;
    [SerializeField] private Color startColour;
    private Renderer flagRederer;

    private PlayerMove player;

    // Start is called before the first frame update
    void Start()
    {
        flagRederer = flag.GetComponent<Renderer>();
        flagRederer.material.color = startColour;
        player = FindObjectOfType<PlayerMove>();
    }

    void OnTriggerEnter(Collider col)
    {
        // Change scene to next level
        if (col.gameObject == player.gameObject)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

        }
    }
}

