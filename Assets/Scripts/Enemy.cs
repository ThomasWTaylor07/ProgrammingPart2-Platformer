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

        leftgroundCheck();
        leftwallCheck();
        rightgroundCheck();
        rightwallCheck();
        
        playerCheck();
        if(!onLeftGround && onRightGround)
        {
            enemeyDirect *= -1;
        }

        else if (!onRightGround && onLeftGround)
        {
            enemeyDirect *= -1;
        }




        if (onLeftWall == true || onRightWall == true)
        {
            enemeyDirect *= -1;
        }

        if (onStomp == true && pc.onGround == false)
        {
            enemy.SetActive(false);
     
        }
    }

    private void FixedUpdate()
    {
        enemyRB.linearVelocityX = enemeyDirect * Time.deltaTime;
    }

    public void leftgroundCheck()
    {
        onLeftGround = Physics2D.OverlapBox(transform.position + groundCheckoffLeft, gcSizeLeft, 0, gcM);
    }

    public void leftwallCheck()
    {
        onLeftWall = Physics2D.OverlapBox(transform.position + wallCheckoffLeft, wcSizeLeft, 0, gcM);
    }

    public void rightgroundCheck()
    {
        onRightGround = Physics2D.OverlapBox(transform.position + groundCheckoffRight, gcSizeRight, 0, gcM);
    }

    public void rightwallCheck()
    {
        onRightWall = Physics2D.OverlapBox(transform.position + wallCheckoffRight, wcSizeRight, 0, gcM);
    }



    public void playerCheck()
    {
        onStomp = Physics2D.OverlapBox(transform.position + playerCheckoff, pcSize, 0, pM);
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckoffLeft, gcSizeLeft);
        Gizmos.DrawWireCube(transform.position + wallCheckoffLeft, wcSizeLeft);
        //Gizmos.DrawWireCube(transform.position + playerCheckoff, pcSize);
        Gizmos.DrawWireCube(transform.position + groundCheckoffRight, gcSizeRight);
        Gizmos.DrawWireCube(transform.position + wallCheckoffRight, wcSizeRight);
      

    }

  
}
