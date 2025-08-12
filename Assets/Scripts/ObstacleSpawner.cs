using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    private float cooldown = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {       
        //get gameManager
        var gm = GameManager.Instance;

        //Ignore if game is over
        if (gm.IsGameOver())
        {
            return;
        }

        //Update cooldown
        cooldown -= Time.deltaTime;
        if (cooldown <= 0f)
        {
            cooldown = gm.obstacleInterval;

            //Spawn obstacle
            GameObject prefab = gm.obstaclePrefabs[Random.Range(0, gm.obstaclePrefabs.Count)];
            float y = Random.Range(gm.obstacleOffsetY.x, gm.obstacleOffsetY.y);
            Vector3 position = new Vector3(gm.obstacleOffsetX, y, 0);
            Quaternion rotation = prefab.transform.rotation;
            Instantiate(prefab, position, rotation);
        }

    }
}
