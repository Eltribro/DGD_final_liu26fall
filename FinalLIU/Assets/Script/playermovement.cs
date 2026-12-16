using UnityEngine;
using UnityEngine.InputSystem;


public class playermovement : MonoBehaviour
{

    //Variables
    public Rigidbody2D rb;
    public float forceamount = 3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         //I want to script the rigidbody from my game object onto this script
        rb = GetComponent<Rigidbody2D>();  
    }

    // Update is called once per frame
    void Update()
    {
         //Make the square move up if I press W
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(Vector2.up * forceamount);
        }

        //Make the square move down if I press S
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(Vector2.down * forceamount);
        }

        //Make the square move left if I press A
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(Vector2.left * forceamount);
        }

        //Make the square move right if I press D
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(Vector2.right * forceamount);
        }
    }
    //On collision change the color of our player/square
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //When the player/square hits any object/sprite on the game
        Debug.Log("hit");
        
    }
}
