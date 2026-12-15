using System;
using System.Drawing;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float enemeyDirect;
    public Rigidbody2D enemyRB;

    public Vector3 groundCheckoffLeft;
    public Vector2 gcSizeLeft;

    public Vector3 wallCheckoffLeft;
    public Vector2 wcSizeLeft;

    public Vector3 groundCheckoffRight;
    public Vector2 gcSizeRight;

    public Vector3 wallCheckoffRight;
    public Vector2 wcSizeRight;

    public Vector3 playerCheckoff;
    public Vector2 pcSize;
    public LayerMask gcM;

    public LayerMask pM;

    public bool onLeftGround;

    public bool onLeftWall;

    public bool onRightGround;

    public bool onRightWall;

    public ColliderDetection cd;

    public bool onStomp;

    public PlayerController pc;

    public GameObject enemy;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Makes sure all the collision checks happen each frame
        leftgroundCheck();
        leftwallCheck();
        rightgroundCheck();
        rightwallCheck();
        playerCheck();

        //If the player is going to fall off on the right side but not the left, change the enemies direction
        if(!onLeftGround && onRightGround)
        {
            enemeyDirect *= -1;
        }

        //If the player is going to fall off on the right side but not the left, change the enemies direction
        if (!onRightGround && onLeftGround)
        {
            enemeyDirect *= -1;
        }

        //If the enemy has hit the left or right wall, change its direction

        if (onLeftWall == true || onRightWall == true)
        {
            enemeyDirect *= -1;
        }

        //If the player and enemy have collided and the player isn't on the ground, destroy the enemy 

        if (onStomp == true && pc.onGround == false)
        {
            enemy.SetActive(false);
     
        }
    }

    private void FixedUpdate()
    {
        //Moves the enemy horizontally in a specific direction
        enemyRB.linearVelocityX = enemeyDirect * Time.deltaTime;
    }

    //Checks if the player is going to fall on its left side
    public void leftgroundCheck()
    {
        onLeftGround = Physics2D.OverlapBox(transform.position + groundCheckoffLeft, gcSizeLeft, 0, gcM);
    }

    //Checks when the player has hit a wall on its left side

    public void leftwallCheck()
    {
        onLeftWall = Physics2D.OverlapBox(transform.position + wallCheckoffLeft, wcSizeLeft, 0, gcM);
    }

    //Checks if the player is going to fall on its right side

    public void rightgroundCheck()
    {
        onRightGround = Physics2D.OverlapBox(transform.position + groundCheckoffRight, gcSizeRight, 0, gcM);
    }

    //Checks when the player has hit a wall on its right side


    public void rightwallCheck()
    {
        onRightWall = Physics2D.OverlapBox(transform.position + wallCheckoffRight, wcSizeRight, 0, gcM);
    }

    //Checks when the player is overlapping with the enemy 

    public void playerCheck()
    {
        onStomp = Physics2D.OverlapBox(transform.position + playerCheckoff, pcSize, 0, pM);
    }

    //Draw the boxes used for collisions
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckoffLeft, gcSizeLeft);
        Gizmos.DrawWireCube(transform.position + wallCheckoffLeft, wcSizeLeft);
        //Gizmos.DrawWireCube(transform.position + playerCheckoff, pcSize);
        Gizmos.DrawWireCube(transform.position + groundCheckoffRight, gcSizeRight);
        Gizmos.DrawWireCube(transform.position + wallCheckoffRight, wcSizeRight);
      

    }

  
}
