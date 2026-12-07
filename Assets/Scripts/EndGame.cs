using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class EndGame : MonoBehaviour
{
    [SerializeField] private Canvas winnerCanvas;
    [SerializeField] private Color flagColour;
    [SerializeField] private GameObject flag;
    private Renderer flagRederer;
    private PlayerMove player;

    void Start()
    {
        flagRederer = flag.GetComponent<Renderer>();
        flagRederer.material.color = flagColour;
        player = FindObjectOfType<PlayerMove>();
    }
    private void OnTriggerEnter(Collider col)
    {
        if(col.gameObject == player.gameObject)
        {
            GameEnd();
        }
    }
    public void GameEnd()
    {
        winnerCanvas.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    
    public void StartEntireGameAgain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - SceneManager.GetActiveScene().buildIndex);
    }
}
