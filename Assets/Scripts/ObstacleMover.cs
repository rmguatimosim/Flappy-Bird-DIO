using UnityEngine;

public class ObstacleMover : MonoBehaviour
{


    // Update is called once per frame
    void FixedUpdate()
    {
        //get gameManager
        var gm = GameManager.Instance;

        //Ignore if game is over
        if (gm.IsGameOver())
        {
            return;
        }
        
        //Move Object
        float x = gm.obstacleSpeed * Time.fixedDeltaTime;
        transform.position -= new Vector3(x, 0, 0);

        //Destroy object
        if (transform.position.x <= -gm.obstacleOffsetX)
        {
            Destroy(gameObject);
        }
    }
}
