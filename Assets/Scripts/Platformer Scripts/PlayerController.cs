using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    float initialJumpVelocity;
    bool wasJumpTriggered;
    public float maxCoyoteTime;
    public float coyoteT;

    [Header("Dash")]
    public float dashForce;
    public float maxDashTime;
    public float dashTime;
    bool canDash;
    private bool isDashing;

    [Header("Bash")]
    public float bashChargingModifer;
    [HideInInspector] public float bashChargeTime;
    public float bashGainTime;
    public float bashLossTime;
    bool isChargingBash = false;
    public float maxBashTime;
    public LayerMask bounceBackLayers;

    [HideInInspector] public bool isBashing;
    public float maxBashSpeed;
    public float bashChargeUpSpeed;
    float timeToReachMaxBashSpeed;
    float timeToStopBashing;
    public float distanceFromShoulder;

    [Header("Climbing")]
    public float climbReachDistance;
    bool canClimbY;
    bool canClimbX;
    float timeToStopClimb;
    float timeToReachMaxClimbSpeed;
    public float maxClimbSpeed;
    public float climbGainTime;
    public float climbLossTime;
    public LayerMask climableLayers;
    public float maxStamina;
    float currentStamina;
    public float staminaUssage;
    public float staminaRegain;
    public Slider staminaSlider;

    [Header("Gun")]
    public Transform pivotObject;
    public float circleRadius;
    public GunController gunController;
    public bool bulletShot;
    float bulletForceTime;
    public float maxBulletForceTime;
    public float bulletForce;
    Transform pivotRotation;
    Vector2 mousePos;
    Vector2 mouseDirection;

    public enum FacingDirection
    {
        left, right
    }

    public enum VisualState
    {
        idle, move, walk, jump
    }

    public UnityEvent<VisualState> onVisualStateChange;
    private VisualState currentVisualState = VisualState.idle;

    public enum ClimbingState
    {
        none, wallClimb, ceilingClimb
    }
    private ClimbingState currentClimbingState = ClimbingState.none;

    // Start is called before the first frame update
    void Start()
    {
        //Varible Calcs (Mostly Acceleration/Deceleration Time) 

        playerRb = GetComponent<Rigidbody2D>();
        timeToReachMaxAcceleration = maxSpeed / speedGainedTime;
        timeToReachStopMoving = maxSpeed / speedLostTime;

        timeToReachMaxBashSpeed = maxBashSpeed / bashGainTime;
        timeToStopBashing = maxBashSpeed / bashLossTime;

        timeToReachMaxClimbSpeed = maxClimbSpeed / climbGainTime;
        timeToStopClimb = maxClimbSpeed / climbLossTime;
        staminaSlider.maxValue = maxStamina;

        gravity = -2 * maxJumpHeight / (jumpedGainedOverTime * jumpedGainedOverTime);
        initialJumpVelocity = 2 * maxJumpHeight / jumpedGainedOverTime;

        pivotRotation = pivotObject.transform;
        transform.parent = pivotRotation;
    }
    void FixedUpdate()
    {
        MovementUpdate(playerInput);
    }

    void Update()
    {
        //Coyote Time Functionality / Timer
        if(IsGrounded() && !wasJumpTriggered)
        {
            coyoteT = 0f;
            canDash = true;
        } 
        else
        {
            coyoteT += Time.deltaTime;
        }

        BashFunctionality();
        climbFunctionality();

        //Stamina Update 
        staminaSlider.value = currentStamina;
        if(IsGrounded())
        {
            currentStamina += staminaRegain * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    private void BashFunctionality()
    {
        Debug.DrawLine(transform.position, transform.position + -Vector3.right * distanceFromShoulder, Color.red);

        //Input Hold determined by OnBash
        if(isChargingBash)
        {
           bashChargeTime += Time.deltaTime * bashChargingModifer;
        }
        else
        {
           bashChargeTime -= Time.deltaTime * timeToStopBashing;
        }

        bashChargeTime = Mathf.Clamp(bashChargeTime, -0f, maxBashTime);

        //Determines if player should be Bashing
        if(!isChargingBash && bashChargeTime > 0f)
        {
           isBashing = true;
        } else
        {
           isBashing = false;
        }

        //Bash Movement
        if(isBashing)
        {
           if(lastFacedDirection == FacingDirection.right)
           {
               velocity.x += 1 * timeToReachMaxBashSpeed * Time.deltaTime;
           }
           else
           {
               velocity.x += -1 * timeToReachMaxBashSpeed * Time.deltaTime; ;
           }

            velocity.x = Mathf.Clamp(velocity.x, -maxBashSpeed, maxBashSpeed);
        }

        //Bash Wall Collision Detection / Bounce. Shoots a raycast from both the Left & Right of the player
        if(isBashing)
        {
            if(Physics2D.Raycast(transform.position, Vector2.right, distanceFromGround, bounceBackLayers) || Physics2D.Raycast(transform.position, -Vector2.right, distanceFromGround, bounceBackLayers) )
            {
                wasJumpTriggered = true;
                coyoteT = maxCoyoteTime;

                if(lastFacedDirection == FacingDirection.left)
                {
                    velocity.x = maxSpeed;
                }
                else
                {
                    velocity.x = -maxSpeed;
                }
                bashChargeTime = 0f;
            }
        }
    }

    void climbFunctionality()
    {
        //Determines what type climb the player can perform. Shoots a raycast to the left & right of the player to see if they can wall climb.
        if (Physics2D.Raycast(transform.position, Vector2.right, distanceFromGround, climableLayers) || Physics2D.Raycast(transform.position, -Vector2.right, distanceFromGround, climableLayers))
        {
            canClimbY = true;
        }
        //Shoots a raycast to the top of the player to see if they can ceiling climb.
        else if(Physics2D.Raycast(transform.position, Vector2.up, distanceFromGround, climableLayers))
        {
            canClimbX = true;
        }
        else
        {
            canClimbX = false;
            canClimbY = false;
            currentClimbingState = ClimbingState.none;
        }

        //Stamina Ussage while Climbing
        if(currentClimbingState == ClimbingState.ceilingClimb || currentClimbingState == ClimbingState.wallClimb)
        {
            currentStamina -= staminaUssage * Time.deltaTime;
            if(currentStamina <= 0)
            {
                currentStamina = 0;
                currentClimbingState = ClimbingState.none;
            }
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        velocity.y = playerRb.linearVelocity.y;

        //State Machine of what movement type the player should be in
        if(!isDashing && !bulletShot && currentClimbingState == ClimbingState.none)
        {
            //Reqular Movement
            velocity = walkUpdate(playerInput, velocity);
        }
        else if(currentClimbingState == ClimbingState.wallClimb || currentClimbingState == ClimbingState.ceilingClimb)
        {
            //Climbing Movement 
            velocity = climbUpdate(playerInput, velocity);
        }
        else if(isDashing)
        {
            //Dash Movement 
            if(lastFacedDirection == FacingDirection.left)
            {
                velocity.x = -dashForce;
            }
            else
            {
                velocity.x = dashForce;
            }

            dashTime += Time.deltaTime;

            if(dashTime >= maxDashTime)
            {
                dashTime = 0f;
                isDashing = false;
            }
        }
        else if(bulletShot)
        {
            //Bullet Force Movement
            velocity = -mouseDirection.normalized * bulletForce;

            bulletForceTime += Time.deltaTime;

            if(bulletForceTime >= maxBulletForceTime)
            {
                bulletForceTime = 0f;
                bulletShot = false;
            }
        }

        //Move the player rigid body
        playerRb.linearVelocity = velocity;

        StateUpdate();
    }

    private void StateUpdate()
    {
        bool isWalking = IsWalking();
        bool isGrounded = IsGrounded();

        switch (currentVisualState)
        {
            case VisualState.idle:
                if (isWalking) 
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;
            case VisualState.walk:
                if (!isWalking)
                {
                    currentVisualState = VisualState.idle;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;
            case VisualState.jump:

                if (isGrounded)
                {
                    if (isWalking)
                    {
                        currentVisualState = VisualState.walk;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                    else
                    {
                        currentVisualState = VisualState.idle;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                }
                break;
            }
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

    private Vector2 climbUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        coyoteT = 0f;

        //Acceleration
        if(currentClimbingState == ClimbingState.wallClimb)
        {
            velocity.y += playerInput.normalized.y * timeToReachMaxClimbSpeed * Time.deltaTime;
            velocity.x = 0f;
        }
        else if(currentClimbingState == ClimbingState.ceilingClimb)
        {
            velocity.x += playerInput.normalized.x * timeToReachMaxClimbSpeed * Time.deltaTime;
            velocity.y = 0f;
        }

        //Max Speed Capp
        if (currentClimbingState == ClimbingState.ceilingClimb)
        {
            velocity.x = Mathf.Clamp(velocity.x, -maxClimbSpeed, maxClimbSpeed);
        }
        else if (currentClimbingState == ClimbingState.wallClimb)
        {
            velocity.y = Mathf.Clamp(velocity.y, -maxClimbSpeed, maxClimbSpeed);
        }

        //Decerlerate
        if (playerInput == Vector2.zero && !isBashing)
        {
            if(currentClimbingState == ClimbingState.ceilingClimb)
            {
                velocity.x -= velocity.normalized.x * timeToStopClimb * Time.deltaTime;
                if (velocity.x < 0.1f && velocity.x > -0.1f)
                {
                    velocity.x = 0f;
                }
            }
            else
            {
                velocity.y -= velocity.normalized.y * timeToStopClimb * Time.deltaTime;
                if (velocity.y < 0.1f && velocity.y > -0.1f)
                {
                    velocity.y = 0f;
                }
            }
        }
        
        //Wall Jumps for Ceiling Climb Only
        if (wasJumpTriggered && currentClimbingState == ClimbingState.wallClimb)
        {
            velocity.y = initialJumpVelocity;
            wasJumpTriggered = false;
            if(lastFacedDirection == FacingDirection.left)
            {
                velocity.x = maxSpeed;
            }
            else
            {
                velocity.x = -maxSpeed;
            }
            currentClimbingState = ClimbingState.none;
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
        //See InputAction Map for controls. Cannot be performed while charging bash or bashing
        if(context.performed && !isChargingBash && !isBashing)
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
        //See InputAction Map for controls. Cannot be performed while dashing.
        if (context.performed && coyoteT < maxCoyoteTime && !isDashing)
        {
            Debug.Log("Jumping");
            wasJumpTriggered = true;
            coyoteT = maxCoyoteTime;
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Cannot be performed while bashing, charging the bash or climbing.
        if (context.performed && canDash && !isBashing && !isChargingBash && currentClimbingState == ClimbingState.none)
        {
            Debug.Log("Dashing is True!");
            isDashing = true;
            canDash = false;
        }
    }

    public void OnBash(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls. Cannot be performed while climbing. Activates bash after the input is let go
        if (context.performed && currentClimbingState == ClimbingState.none)
        {
            Debug.Log("Charging Bash");
            isChargingBash = true;
            playerInput = Vector2.zero;
        }

        else if (context.canceled)
        {
            Debug.Log("Charging Bash");
            isChargingBash = false;
            playerInput = Vector2.zero;
        }
    }

    public void OnClimb(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls
        //Checks to see if the player is able to climb on the ceiling or wall
        if (context.performed)
        {
            if(canClimbY)
            {
                if(lastFacedDirection == FacingDirection.right)
                {
                    velocity.x = 0.5f;
                }
                else
                {
                    velocity.x = -0.5f;
                }
                currentClimbingState = ClimbingState.wallClimb;
                playerInput.x = 0f;
            }
            else if(canClimbX)
            {
                velocity.y = 0.5f;
                currentClimbingState = ClimbingState.ceilingClimb;
                playerInput.y = 0f;
            }
            Debug.Log("Is climbing");
        }
        else if (context.canceled)
        {
            currentClimbingState = ClimbingState.none;
        }
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        //Only works with mouse input. Update the pivot rotation
        if(context.performed == true)
        {
            mousePos = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
            mouseDirection = mousePos - (Vector2)transform.position;
            pivotObject.up = mouseDirection;
        }
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        //See InputAction Map for controls
        if (context.performed == true)
        {
            bulletShot = true;
            gunController.Shoot(mouseDirection);
        }
    }
}
