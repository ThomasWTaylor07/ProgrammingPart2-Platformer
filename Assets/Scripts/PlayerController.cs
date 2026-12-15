using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    //public ColliderDetection cd;


    public BoxCollider2D bc2d;

    public TrailRenderer tr;

    public int dashA;

    public Rigidbody2D rg2d;

    public int jumpA;

    public float dashDirection;

    public float CT;

    public float CTMax;
    public enum FacingDirection
    {
        left, right
    }

    FacingDirection fd;


    public Animator anim;

    public Vector2 playerInput;

    public float jumpT;

    public bool isWalking;

    public float apexHeight = 3f;

    public float apexTime = 0.5f;

    public bool onGround;

    public bool direction;

    public Vector3 detecetion;

    public float pYspeed;

    public float pXspeed;

    public float gravity;

    public float jVelocity;

    public Vector2 dashForce;

    public float groundCheckoff = 0.6f;
    public Vector2 gcSize = new(0.5f, 0.1f);
    public LayerMask gcM;

    private bool isJumping;

    public bool isDashing;

    public float dashMax;

    public float dashTime;

    public float termVel;

    public float jVelocity2;

    public float jVelocity3;

 





    void Start()
    {
       //Sets the player's gravity scale, and movement speed in the X axis
        rg2d.gravityScale = 0;
        pXspeed = 4;
        
        //Sets the player's gravity when falling and maximum fall speed
        gravity = apexHeight * -2f / Mathf.Pow(apexTime, 2);
        termVel = -2 * jVelocity;
        //Sets the velocity for the single, double and triple jump
        jVelocity = 3f * apexHeight / apexTime;
        jVelocity2 = 2f * apexHeight / apexTime; 
        jVelocity3 = 1.5f * apexHeight / apexTime; 
        
    }

    void Update()
    {

        //Checks whether the player is on the ground every frame
        groundCheck();
        //If the player isn't dashing, let the move normally
        if (isDashing == false)
        {
            //Moves the player to the left when the left arrow key is pressed, changing their animation and direction as well
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                playerInput = new Vector2(-pXspeed, pYspeed);
                isWalking = true;
                fd = FacingDirection.left;
                //Add a dash force that sends the player to the left when dashing
                dashForce.x = -dashDirection;

            }
            //Moves the player to the right when the right arrow key is pressed, changing their animation and direction as well
            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput = new Vector2(pXspeed, pYspeed);
                isWalking = true;
                fd = FacingDirection.right;
                //Add a dash force that sends the player to the right when dashing
                dashForce.x = dashDirection;


            }


            //If no horizontal direction is being pressed, don't move the player horizontally and stop their walking animaton and
            //stop the player from dashing
            else if (!Keyboard.current.leftArrowKey.isPressed && !Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput = new Vector2(0, pYspeed);
                isWalking = false;
                dashForce = new Vector2(0, 0);
            }


            //If the keyboard is being pressed, let the player jump
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                isJumping = true;


            }

            //If the player is pressing Z and has not used a dash, let them dash
            if (Keyboard.current.zKey.wasPressedThisFrame && dashA == 0)
            {
                isDashing = true;
            }

            //Add a dash force that sends the player up when dashing
            if (Keyboard.current.upArrowKey.isPressed)
            {
                dashForce.y = dashDirection;

            }

            //Add a dash force that sends the player down when dashing
            else if (Keyboard.current.downArrowKey.isPressed)
            {
                dashForce.y = -dashDirection;

            }
        }
    }





    private void FixedUpdate()
    {
       // If the player isn't dashing or on the ground, let them fall
        if (isDashing == false)
        {
            if (!onGround)
            {
                playerInput.y = Mathf.Clamp(playerInput.y, termVel, playerInput.y);
                playerInput.y += gravity * Time.deltaTime;

                //Changes the jumpA value to start the double jump if the player isn't on the ground and jumping
                if (isJumping && !onGround && jumpA < 4)
                {

                    if (jumpA == 2)
                    {

                        jumpA = 3;

                    }


                }

                //If the player can double jump and is pressing the space bar, give them a new jump velocity and allow them to jump again
                if (isJumping && !onGround && jumpA == 3)
                {
                    playerInput.y = jVelocity2;
                    if (jumpA == 3)
                    {
                        jumpA = 4;
                        isJumping = false;
                    }





                }

                //If the player doesn't jump after getting access to double jump, let them fall

                else if (!isJumping)
                {
                    playerInput.y += gravity * Time.deltaTime;

                }


                //If the player can triple jumping and is pressing the space bar, give them a new jump velocity and stop them from jumping again
                if (isJumping && !onGround && jumpA == 4)
                {
                    playerInput.y = jVelocity3;
                    if (jumpA == 4)
                    {
                        jumpA = 5;
                        isJumping = false;
                    }





                }

                //If the player has used up all their jumps, let them fall

                if (jumpA == 5)
                {
                    playerInput.y += gravity * Time.deltaTime;
                }




                //If the player is off the ground and hasn't jumped yet, start a timer
                if (!isJumping && jumpA == 1)
                    CT += Time.deltaTime;

                //If they are within a certain time, let them jump if they want to
                if (CT < CTMax)
                {
                    if (isJumping && jumpA < 2)
                    {
                        jumpA = 1;




                    }
                    //If they are over a certain time, let them fall
                    else if (CT > CTMax)
                    {
                        playerInput.y = Mathf.Clamp(playerInput.y, termVel, playerInput.y);
                        playerInput.y += gravity * Time.deltaTime;
                    }

                }
            }

        }

        //If the player is on the ground and can jump, let them jump by giving them jump velocity
        if (onGround && jumpA < 4)
            {
                if (isJumping)
                {

                    playerInput.y += jVelocity;
                //Give the player the ability to double jump
                    if (jumpA == 1)
                    {
                        jumpA = 2;
                        isJumping = false;
                    }



                }



            }
        

        //If the player is on the ground ansd is not moving, reset all air based variables
        if (onGround && playerInput.y < 0)
        {
            
            isJumping = false;
            playerInput.y = 0;
            jumpA = 0;
            CT = 0;
            jumpT = 0;
        }

        //If the player is dashing, add a force to their rigidbody, and make sure they can't dash again
        if (isDashing == true && dashTime < dashMax)
        {
            rg2d.AddForce(dashForce, ForceMode2D.Impulse);
            //Creates a trail renderer that follows the player while they dash
            tr.emitting = true;
            dashA = 1;

            //If there isn't a dash force in the Y axis, stop the player from moving in the Y axis
            if (dashForce.y == 0)
            {
                rg2d.linearVelocityY = 0;
                jVelocity = 0;

                pYspeed = 0;
            }


            //Start a timer that counts how long the player can dash for
            dashTime += Time.deltaTime;

        }

        //If the timer has run out of time stop the dash from happening and reset dash time

        else if (dashTime >= dashMax)
        {
            tr.emitting = false;
            dashTime = 0;
            isDashing = false;


        }


        //If the player isn't dashing, move charcater
        else
        {

            MovementUpdate(playerInput);

        }

        //If the player is on the ground and not dashing, reset jump values that may have been altered by dashing
        if (isDashing == false && onGround)
        {
            dashA = 0;
            jVelocity = 3 * apexHeight / apexTime; ;




            if (jumpA == 0)
            {
                jumpA = 1;
            }
        }

        //If the player lands on the ground, set isJumping to false
        if (onGround)
        {
            isJumping = false;

        }



    }
    //Update the movement based on the players input in update
    private void MovementUpdate(Vector2 playerInput)
    {
        rg2d.linearVelocity = playerInput;
        pYspeed = rg2d.linearVelocity.y;
    }

    //Return a boolean used for the Dig Warrior's walking animation to work
    public bool IsWalking()
    {

        return isWalking;


    }


    //Return a boolean used for the Dig Warrior's animator to know whether the player is on the ground
    public bool IsGrounded()
    {

        return onGround;

    }
    //Retruns an enum that is used to flip the Dig Warrior's sprite based on the direction it is moving in
    public FacingDirection GetFacingDirection() 
    {
        return fd;
    }

    //Check for whether the player is on the ground
    private void groundCheck()
    {
        onGround = Physics2D.OverlapBox(transform.position + Vector3.down * groundCheckoff, gcSize, 0, gcM);
    }

    //Draw the over lap box that is checking for ground collision
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + Vector3.down * groundCheckoff, gcSize);
    }



}