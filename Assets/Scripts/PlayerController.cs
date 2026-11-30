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

    [Header("Dash")]
    public float dashForce;
    public float maxDashTime;
    public float dashTime;
    bool canDash;

    [Header("Bash")]
    //bool isChargingBash = false;
    public float bashCharge;
    bool isChargingBash = false;
    public float maxBashTime;
    bool isBashing;
    public float bashSpeed;


    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        idle, move, walk, jump
    }

    private MoveState currentMoveState = MoveState.idle;

    private bool isDashing;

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
            canDash = true;
        } 
        else
        {
            coyoteT += Time.deltaTime;
        }

        //if(isChargingBash)
        //{
        //    bashCharge += Time.deltaTime;
        //}
        //else
        //{
        //    bashCharge -= Time.deltaTime;
        //}

        //bashCharge = Mathf.Clamp(bashCharge, -0f, maxBashTime);

        //if(!isChargingBash && bashCharge > 0f)
        //{
        //    isBashing = true;
        //} else
        //{
        //    isBashing = false;
        //}

        //if(isBashing)
        //{
        //    if(lastFacedDirection == FacingDirection.right)
        //    {
        //        velocity.x += 1.5f * timeToReachMaxAcceleration * Time.deltaTime; ;
        //    }
        //    else
        //    {
        //        velocity.x += -1 * timeToReachMaxAcceleration * Time.deltaTime; ;
        //    }
        //}


    }

    private void MovementUpdate(Vector2 playerInput)
    {
        velocity.y = playerRb.linearVelocity.y;

        if(!isDashing)
        {
            velocity = walkUpdate(playerInput, velocity);
        }
        else
        {
            if(lastFacedDirection == FacingDirection.left)
            {
                //playerRb.AddForce(new Vector2(-dashForce, 0f), ForceMode2D.Impulse);
                //playerRb.linearVelocityX = -dashForce;
                velocity.x = -dashForce;
            }
            else
            {
                //playerRb.linearVelocityX = -dashForce;
                //playerRb.AddForce(new Vector2(dashForce, 0f), ForceMode2D.Impulse);
                velocity.x = dashForce;
            }

            dashTime += Time.deltaTime;

            if(dashTime >= maxDashTime)
            {
                dashTime = 0f;
                isDashing = false;
            }
        }

        //Move the player rigid body
        playerRb.linearVelocity = velocity;
    }

    private Vector2 walkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        //Acceleration
        velocity.x += playerInput.normalized.x * timeToReachMaxAcceleration * Time.deltaTime;


        //Max Speed Capp
        if (!isBashing)
        {
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }

        //Decerlerate
        if (playerInput == Vector2.zero && !isBashing)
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

        return velocity;
    }


    public bool IsWalking()
    {
        //Animator bool to see if the player is Walking
        return playerRb.linearVelocityX != 0;
    }
    public bool IsGrounded()
    {
        //To see if the player can jump or not, also determines animation. Shoots a raycast detecting for any layer considered ground
        Debug.DrawLine(transform.position, transform.position + Vector3.down * distanceFromGround, Color.red);
        //Order of parameters matters 
        return Physics2D.Raycast(transform.position, Vector2.down, distanceFromGround, groundLayer);

    }

    private FacingDirection lastFacedDirection;
    public FacingDirection GetFacingDirection()
    {
        if(velocity.x >= 0.1)
        {
            lastFacedDirection = FacingDirection.right;
        }
        else if (velocity.x <= -0.1)
        {
            lastFacedDirection = FacingDirection.left;
        }

        //Gets previous facing direction, so the player dosnt always face a certain after moving is completed
        return lastFacedDirection;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Works with controllers 
        if(context.performed && !isChargingBash)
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
        if (context.performed && coyoteT < maxCoyoteTime && !isDashing)
        {
            Debug.Log("Jumping");
            wasJumpTriggered = true;
            coyoteT = maxCoyoteTime;
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Works with controllers 
        if (context.performed && canDash)
        {
            Debug.Log("Dashing is True!");
            isDashing = true;
            canDash = false;
        }
    }

    public void OnBash(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Works with controllers 
        if (context.performed)
        {
            Debug.Log("Charging Bash");
            isChargingBash = true;
        }
    }
}
