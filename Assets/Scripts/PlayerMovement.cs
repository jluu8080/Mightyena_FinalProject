using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator;
    public float rotateSpeed = 200f;
    private float yaw;
    public float inputMultipler = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = true;
        yaw = transform.eulerAngles.y;
    }

    // Update is called once per frame
    void Update()
    {
        //Change input multipler based on number keys
        ChangeInputMultiplier();

        //Get Horizontal input & rotate the player
        float horizontalInpput = Input.GetAxis("Horizontal");
        float deltaRotation = horizontalInpput * rotateSpeed * Time.deltaTime;
        
        yaw += deltaRotation;

        transform.eulerAngles = new Vector3(0, yaw, 0);

        //Get vertical Input & move the player forward/backward
        float verticalInput = Input.GetAxis("Vertical");
        verticalInput *= inputMultipler;

        float speed01 = Mathf.Clamp01(verticalInput);
        animator.SetFloat("Speed", speed01);

        transform.position += transform.forward * verticalInput * Time.deltaTime * 15f; // tweak #f for speed, this line literally moves the character forcefully via code.
    }

    void ChangeInputMultiplier()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            inputMultipler = 0.1f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            inputMultipler = 0.2f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            inputMultipler = 0.3f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            inputMultipler = 0.4f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            inputMultipler = 0.5f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            inputMultipler = 0.6f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            inputMultipler = 0.7f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            inputMultipler = 0.8f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            inputMultipler = 0.9f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            inputMultipler = 1f;
        }
    }

    /*
    void OnAnimatorMove()
    {
        transform.position += animator.deltaPosition;
        // Rotation is handled in Update() for more responsive turning
    }*/
}
