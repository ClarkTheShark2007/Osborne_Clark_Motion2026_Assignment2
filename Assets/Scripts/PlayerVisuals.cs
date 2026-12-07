using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script manages updating the visuals of the character based on the values that are passed to it from the PlayerController.
/// NOTE: You shouldn't make changes to this script when attempting to implement the functionality for the W10 journal.
/// </summary>
public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;

    private int isWalkingHash, isGroundedHash;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        isWalkingHash = Animator.StringToHash("IsWalking");
        isGroundedHash = Animator.StringToHash("IsGrounded");
    }

    // Update is called once per frame
    void Update()
    {
        VisualsUpdate();
    }

    public void changeAnimation(PlayerController.VisualState newState) 
    {
        Debug.Log("" + newState.ToString());
        switch(newState)
        {
            case PlayerController.VisualState.idle:
                animator.Play("Idle");
                break;

            case PlayerController.VisualState.walk:
                animator.Play("Walking");
                break;

            case PlayerController.VisualState.jump:
                animator.Play("Jumping");
                break;
        }
    }

    //It is not recommended to make changes to the functionality of this code for the W10 journal.
    private void VisualsUpdate()
    {
        switch (playerController.GetFacingDirection())
        {
            case PlayerController.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerController.FacingDirection.right:
            default:
                bodyRenderer.flipX = false;
                break;
        }
    }
}
