using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody thisRigidBody;
    public float jumpPower = 10;
    public float jumpInterval = 0.5f;
    private float jumpCooldown = 0;

    void Start()
    {
        thisRigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //get gameManager
        var gm = GameManager.Instance;

        //Update cooldown
        jumpCooldown -= Time.deltaTime;
        bool canJump = jumpCooldown <= 0;
        bool isGameActive = !gm.IsGameOver();
        //Jump!
        if (canJump && isGameActive)
        {
            bool jumpInput = Input.GetKey(KeyCode.Space);
            if (jumpInput)
            {
                Jump();
            }
        }
        //Toggle gravity
        this.thisRigidBody.useGravity = isGameActive;
        if (!isGameActive)
        {
            this.thisRigidBody.linearVelocity = Vector3.zero;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        OnCustomCollisionEnter(other.gameObject);
    }
    void OnCollisionEnter(Collision other)
    {
        OnCustomCollisionEnter(other.gameObject);
    }

    private void OnCustomCollisionEnter(GameObject other)
    {
        GameManager gm = GameManager.Instance;
        bool isSensor = other.CompareTag("Sensor");
        if (isSensor)
        {
            //Score!
            gm.score++;
            Debug.Log("Pontuou! Score: " + gm.score + " pontos!");
        }
        else
        {
            //Game over
            gm.EndGame();            
        }
    }

    private void Jump()
    {
        //Reset cooldown
        jumpCooldown = jumpInterval;

        //Apply force
        thisRigidBody.linearVelocity = Vector3.zero;
        thisRigidBody.AddForce(new Vector3(0, jumpPower, 0), ForceMode.Impulse);
    }
}
