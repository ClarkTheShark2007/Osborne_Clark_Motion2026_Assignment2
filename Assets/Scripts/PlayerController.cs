using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D playerRb;
    Vector2 playerInput;

    //Everything is seperated by headers to make it easier to see in the editor
    [Header("Horziontal Movement")]
    public float maxSpeed;
    [SerializeField] Vector2 velocity;
    float timeToReachMaxAcceleration; 
    public float speedGainedTime;
    float timeToReachStopMoving; 
    public float speedLostTime;
    
    [field: Header("Vertical Movement")]
    public LayerMask groundLayer;
    public float distanceFromGround;
    [SerializeField] Vector2 jumpVelocity;
    public float maxJumpHeight;
    public float jumpedGainedOverTime;
    float gravity;
    public float maxGravity; 
    public float initialJumpVelocity;
    bool wasJumpTriggered;
    public float maxCoyoteTime;
    float coyoteT;


    public enum FacingDirection
    {
        left, right
    }

    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        timeToReachMaxAcceleration = maxSpeed / speedGainedTime;
        timeToReachStopMoving = maxSpeed / speedLostTime;

        gravity = -2 * maxJumpHeight / (jumpedGainedOverTime * jumpedGainedOverTime);
        initialJumpVelocity = 2 * maxJumpHeight / jumpedGainedOverTime;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MovementUpdate(playerInput);
    }

    void Update()
    {
        if(IsGrounded() && !wasJumpTriggered)
        {
            coyoteT = 0f;
        } 
        else
        {
            coyoteT += Time.deltaTime;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        velocity.y = playerRb.linearVelocity.y;

        //Acceleration
        velocity.x += playerInput.normalized.x * timeToReachMaxAcceleration * Time.deltaTime;


        //Max Speed Capp
        velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);


        if (playerInput == Vector2.zero)
        {
            velocity.x -= velocity.normalized.x * timeToReachStopMoving * Time.deltaTime;
            if (velocity.x < 0.1f && velocity.x > -0.1f)
            {
                velocity.x = 0f;
            }
        }

        //Apply gravity that is calcuted over time
        if (!IsGrounded())
        {
            velocity.y += gravity * Time.deltaTime;
        }

        //Terminal Velocity, editable in inspector
        velocity.y = Mathf.Clamp(velocity.y, maxGravity, initialJumpVelocity);

        //If player provides input for a jump, give them the intial jump velocity 
        if (wasJumpTriggered)
        {
            velocity.y = initialJumpVelocity;
            wasJumpTriggered = false;
        }

        //Move the player rigid body
        playerRb.linearVelocity = velocity;
    }


    public bool IsWalking()
    {
        //Animator bool to see if the player is Walking
        if(playerInput == Vector2.zero)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool IsGrounded()
    {
        //To see if the player can jump or not, also determines animation. Shoots a raycast detecting for any layer considered ground
        return Physics2D.Raycast(transform.position, Vector2.down, distanceFromGround, groundLayer);

    }

    private FacingDirection lastFacedDirection;
    public FacingDirection GetFacingDirection()
    {
        if(playerInput.x >= 0.1)
        {
            lastFacedDirection = FacingDirection.right;
        }
        else if (playerInput.x <= -0.1)
        {
            lastFacedDirection = FacingDirection.left;
        }

        //Gets previous facing direction, so the player dosnt always face a certain after moving is completed
        return lastFacedDirection;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Works with controllers 
        if(context.performed)
        {
            playerInput = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            playerInput = context.ReadValue<Vector2>();

        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Works with controllers 
        if (context.performed && coyoteT < maxCoyoteTime)
        {
            Debug.Log("Jumping");
            wasJumpTriggered = true;
            coyoteT = maxCoyoteTime;
        }
    }
}
