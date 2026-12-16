using UnityEngine;

public class Spike : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //once it the player hits the spikes it will send it to his start position based on the startPosition value
            collision.gameObject.transform.position = collision.gameObject.GetComponent<PlayerMovement>().startPosition;

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            rb.linearVelocity = Vector2.zero;
        }
    }
}