using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public float obstacleInterval = 1;
    public float obstacleSpeed = 10;
    public Vector2 obstacleOffsetY = new Vector2(0, 0);
    public float obstacleOffsetX = 0;
    [FormerlySerializedAs("prefabs")]
    public List<GameObject> obstaclePrefabs;
    [HideInInspector]
    public int score;

    private bool isGameOver = false;

    void Awake()
    {
        //Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
    public void EndGame()
    {
        isGameOver = true;
        Debug.Log("Game over! Your score was: " + score);

        //Reload scene
        StartCoroutine(ReloadScene(2));
    }

    private IEnumerator ReloadScene(float delay)
    {
        //Wait 2 seconds (delay)
        yield return new WaitForSeconds(delay);

        //Reload scene
        string sceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
        Debug.Log("Relaod please!!!");

    }
    

}
