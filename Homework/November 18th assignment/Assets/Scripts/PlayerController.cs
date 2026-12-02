using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class PlayerController : MonoBehaviour
{
    //set values for physics
    [SerializeField] private float speed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float gravity;
    public playStat playStats;

//
    private CharacterController controller;
    private Vector2 moveInput;
    private Vector3 velocity;
    //Gameobject so we can dictate which opjects we want to mess with
    public GameObject projectile;
    public Rigidbody r;
    //offset for the projectile to spawn in front of the player
    public Vector3 offset = new Vector3(2, 0, 0);
    
    void Start()
    {
        //creating the controller 
        controller = GetComponent<CharacterController>();

        speed = playStats.getSpeed();
        jumpHeight = playStats.getJumpHeight();
        gravity = playStats.getGravity();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log("Moving");
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && controller.isGrounded)
        {
            Debug.Log("Jumping");
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        }
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
     Instantiate(projectile, transform.position, transform.rotation);
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        Debug.Log("Dashing");
        velocity.x = speed * 2;
        StartCoroutine(wait());
    }

    private IEnumerator wait()
    {
        yield return new WaitForSeconds(1);
        velocity.x = 0;
    }
}
