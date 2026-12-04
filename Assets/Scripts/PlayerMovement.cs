using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{  
    [Header("Variables")]
    [SerializeField] private float travelDist = 1f;
    //increases the amount of units passed per cooldown
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float verticalVelocity;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float movementCooldown = 0.5f;
    [SerializeField]private float nextMovementTime;
    public bool Inchingmovement = false;
    public bool Fluidmovement = false;
    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }


    void Update()
    {
        Movement();
        Gravityisaforce();
    }

    void Movement()
    {
        //player moves 1 unit per each button press
        //WASD, CONTROLLER joystick, HANDS later
        if (Inchingmovement == true)
        {
        if (Time.time < nextMovementTime)
        {return;}

        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            direction += Vector3.forward;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            direction += Vector3.back;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            direction += Vector3.left;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            direction += Vector3.right;
        }

        if (direction != Vector3.zero)
        {
            controller.Move(direction.normalized * travelDist);
            nextMovementTime = Time.time + movementCooldown;
        }
        }

        if (Fluidmovement == true)
        {
            //regular movement script
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            Vector3 movement = new Vector3
            (horizontal, 0f, vertical);
            controller.Move(movement * speed * Time.deltaTime);
        }
    
    }

    void Gravityisaforce()
    {
        if (controller.isGrounded)
        {
            verticalVelocity = 0f;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    
    }
}
