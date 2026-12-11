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

    public float DF;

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

    public float jumpT2;

    public bool isWalking;

    public float apexHeight = 3f;

    public float apexTime = 0.5f;

    public bool onGround;

    public bool direction;

    public Vector3 detecetion;

    public float pY;

    public float pX;

    public float gravity;

    public float jVelocity;

    public Vector2 dashForce;

    public float groundCheckoff = 0.6f;
    public Vector2 gcSize = new(0.5f, 0.1f);
    public LayerMask gcM;

    private bool isJumping;

    public bool isDashing;

    public float dashAmount;

    public float dashTime;

    public float termVel;

    public float jVelocity2;

    public float jVelocity3;

    public bool jump1;

    public bool jump2;

    public bool jump3;

    



    void Start()
    {
        rg2d.gravityScale = 0;
        pX = 4;
        bc2d.isTrigger = false;

        gravity = apexHeight * -2f / Mathf.Pow(apexTime, 2);
        jVelocity = 2 * apexHeight / apexTime;
        jVelocity2 = 2f * 2f / 1f;
        jVelocity3 = 2f * 1.4f / 1.5f;
        termVel = -2 * jVelocity;
    }

    void Update()
    {


        groundCheck();

        if (isDashing == false)
        {

            if (Keyboard.current.leftArrowKey.isPressed)
            {
                playerInput = new Vector2(-pX, pY);
                isWalking = true;
                fd = FacingDirection.left;
                dashForce.x = -DF;

            }

            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput = new Vector2(pX, pY);
                isWalking = true;
                fd = FacingDirection.right;
                dashForce.x = DF;


            }



            else if (!Keyboard.current.leftArrowKey.isPressed && !Keyboard.current.rightArrowKey.isPressed)
            {
                playerInput = new Vector2(0, pY);
                isWalking = false;
                dashForce = new Vector2(0, 0);
            }



            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                isJumping = true;
               

            }
   
                    Debug.Log(isJumping);

                    if (Keyboard.current.zKey.wasPressedThisFrame && dashA == 0)
                    {
                        isDashing = true;
                    }

                    if (Keyboard.current.upArrowKey.isPressed)
                    {
                        dashForce.y = DF;

                    }

                    else if (Keyboard.current.downArrowKey.isPressed)
                    {
                        dashForce.y = -DF;

                    }
                }
            }
        
    



    private void FixedUpdate()
    {
        if (isDashing == false)
        {
            if (!onGround)
            {
                playerInput.y = Mathf.Clamp(playerInput.y, termVel, playerInput.y);
                playerInput.y += gravity * Time.deltaTime;

                if (isJumping && !onGround && jumpA < 4)
                {
                   
                    if (jumpA == 2)
                    {
                   
                        jumpA = 3;
                       
                    }

                    if (jumpA == 3)
                    { }
                }



                if (jumpA == 3 && !onGround)
                {

                    playerInput.y = jVelocity2;
                    jumpT += Time.deltaTime;
                    if (jumpT >= 0.4)
                    {
                        jumpA = 4;
                    }






                }

                if(jumpA == 4 && !onGround)
                {
                    jumpT = 0;
                    if(Keyboard.current.spaceKey.isPressed)
                    {
                        
                        playerInput.y += jVelocity3;
                        jumpT2 += Time.deltaTime;
                        if (jumpT2 >= 0.2)
                        {
                            jumpA = 5;
                        }


                    }


                    
                }

                if(jumpA == 5 && !onGround)
                {
                    playerInput.y = Mathf.Clamp(playerInput.y, termVel, playerInput.y);
                    playerInput.y += gravity * Time.deltaTime;
                }

        


                //else if (!isJumping && !onGround && jumpA == 3)
                //{
                //    playerInput.y += gravity * Time.deltaTime;

                //}



             

                if (isDashing)
                {
                    playerInput.y = dashForce.y;
                }



                if (!isJumping && jumpA == 1)
                    CT += Time.deltaTime;
                if (CT < CTMax)
                {
                    if (isJumping && jumpA < 2)
                    {
                        playerInput.y = jVelocity;
                      



                    }

                    else if (CT > CTMax)
                    {
                        playerInput.y = Mathf.Clamp(playerInput.y, termVel, playerInput.y);
                        playerInput.y += gravity * Time.deltaTime;
                    }

                }

            }

            if (onGround && jumpA < 4)
            {
                if (isJumping)
                {

                    playerInput.y = jVelocity;
                    if (jumpA == 1)
                    {
                        jumpA = 2;
                    }



                }



            }
        }


        if (onGround && playerInput.y < 0)
        {
            isJumping = false;
            playerInput.y = 0;
            jumpA = 0;
            CT = 0;
            jumpT = 0;


        }
    

        if (isDashing == true && dashTime < dashAmount)
        {
            rg2d.AddForce(dashForce, ForceMode2D.Impulse);
            tr.emitting = true;
            dashA = 1;
            if (dashForce.y == 0)
            {
                rg2d.linearVelocityY = 0;
                jVelocity = 0;
                
                pY = 0;
            }

            
            
            dashTime += Time.deltaTime;
            
        }

        else if(dashTime >= dashAmount)
        {
            tr.emitting = false;
            dashTime = 0;
            isDashing = false;
            

        }

        

        else
        {

            MovementUpdate(playerInput);

        }

        if (isDashing == false && onGround)
        {
            dashA = 0;
            
            jVelocity = 2 * apexHeight / apexTime;


            if (jumpA == 0)
            {
                jumpA = 1;
            }
        }

        if(onGround)
        {
            isJumping = false;
            
        }

        

    }

    private void MovementUpdate(Vector2 playerInput)
    {
        rg2d.linearVelocity = playerInput;
        pY = rg2d.linearVelocity.y;
    }

    public bool IsWalking()
    {

        return isWalking;


    }
    public bool IsGrounded()
    {

        return onGround;

    }

    public FacingDirection GetFacingDirection()
    {
        return fd;
    }

    private void groundCheck()
    {
        onGround = Physics2D.OverlapBox(transform.position + Vector3.down * groundCheckoff, gcSize, 0, gcM);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + Vector3.down * groundCheckoff, gcSize);
    }



}
