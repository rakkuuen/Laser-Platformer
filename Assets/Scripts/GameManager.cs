using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private PlayerMove player;
    [SerializeField] private Canvas gameOverCanvas;

    private LogFile log;

    static private GameManager instance;
    static public GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("There is no GameManager instance in the scene.");
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance != null)
        {
            // Destroy duplicates
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    [SerializeField] private Transform startingPosition;
    private Transform lastCheckpoint;
    // Start is called before the first frame update
    void Start()
    {
        lastCheckpoint = startingPosition;
        player = FindObjectOfType<PlayerMove>();
        log = FindObjectOfType<LogFile>();
    }

    public void Checkpoint(Transform checkpoint)
    {
        lastCheckpoint = checkpoint;
        Debug.Log("Checkpoint location: ", lastCheckpoint);
        LogData("Checkpoint Reached :" + lastCheckpoint.gameObject.name);
    }

    public void Death()
    {
        gameOverCanvas.gameObject.SetActive(true);
        LogData("Player Died");
        LogData("Player Died");
        Time.timeScale = 0;

    }

    public void Continue()
    {
        gameOverCanvas.gameObject.SetActive(false);
        LogData("Loading from checkpoint " + lastCheckpoint.gameObject.name);
        player.transform.position = lastCheckpoint.position;
        Time.timeScale = 1;

    }

    public void StartAgain()
    {
        Time.timeScale = 1;
        LogData("Loading the scene again");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
    void LogData(string playerState)
    {
        Scene scene = SceneManager.GetActiveScene();
        log.WriteLine(playerState,Time.time,scene.name,player.transform.position);
    }
}
