using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    private float walkSpeed = 2f;
    private float sprintSpeed = 4f;
    private float currentSpeed;

    [SerializeField] private Animator animator;

    bool isSprinting;
    bool sprintingOn;

    private void Start()
    {
        currentSpeed = walkSpeed;
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            isSprinting = true;
            Running(sprintSpeed);
        }
        else
        {
            Walking(walkSpeed);
        }
        

        //Disable animation
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) | Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D) && !isSprinting)
        {
            animator.SetBool("Walking", false);
        }
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) | Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D) && isSprinting)
        {
            animator.SetBool("Running", false);
        }
        if(Input.GetKeyUp(KeyCode.LeftShift))
        {
            animator.SetBool("Running", false);
            isSprinting = false;
        }
    }

    private void Walking(float speed)
    {
        Vector3 inputDirection = new Vector3(0, 0, 0);
        if (Input.GetKey(KeyCode.W))
        {
            inputDirection.z += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputDirection.z -= 1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputDirection.x -= 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputDirection.x += 1f;
        }

       
        animator.SetBool("Walking", inputDirection != Vector3.zero);
        Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
    }
    private void Running(float speed)
    {
        Debug.Log("Sprint speed: " + speed);
        Vector3 inputDirection = new Vector3(0, 0, 0);
        if (Input.GetKey(KeyCode.W))
        {
            inputDirection.z += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputDirection.z -= 1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputDirection.x -= 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputDirection.x += 1f;
        }

        Debug.Log("Running");
        animator.SetBool("Running", inputDirection != Vector3.zero);
        Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
    }  
}
    
