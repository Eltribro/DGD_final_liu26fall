using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
   
   //the varible that will sotre the start x and y of the player
    public Vector2 startPosition;
   //speed of the player
    public float speed = 15f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    //
    private Vector2 direction;
   
   //the varible that will check if the player is moving or not
    private bool isMoving = false;

    //this will check for the movement of x and y on a 360 angle
    private ContactFilter2D filter;

    //this will check for a collider2d to detect
    private RaycastHit2D[] hits = new RaycastHit2D[10];

    void Start()
    {
        //the beginning point of the player
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        //set the gravity of the player to 0
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        filter.useTriggers = false;
       
    }

    void Update()
    {
        // Only accept input when the player has stopped
        if (isMoving)
           {
            return;
           }

        Vector2 input = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W))
            
            input = Vector2.up;
            
        else if (Input.GetKeyDown(KeyCode.S))
            input = Vector2.down;

        else if (Input.GetKeyDown(KeyCode.A))
            input = Vector2.left;

        else if (Input.GetKeyDown(KeyCode.D))
            input = Vector2.right;

        if (input != Vector2.zero)
            StartMoving(input);
    }

    void StartMoving(Vector2 newDirection)
    {
        // Check if something is blocking the direction
        int hitCount = playerCollider.Cast(
            newDirection,
            filter,
            hits,
            0.1f
        );

        if (hitCount > 0)
            return;

        direction = newDirection;
        isMoving = true;
    }

    void FixedUpdate()
    {
        if (isMoving)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Stop when hitting a solid object
        rb.linearVelocity = Vector2.zero;
        isMoving = false;
    }
}