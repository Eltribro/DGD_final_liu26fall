using UnityEngine;
using System.Collections;

public class MovingWall : MonoBehaviour
{
   //speed of the square
    public float speed = 3f;
   
   // the distance it covers
    public float distance = 3f;
    
    //the time you will need to wait to activate it
    public float waitTime = 5f;

    private Vector2 startPosition;

    void Start()
    {
        startPosition = transform.position;

        StartCoroutine(MoveWall());
    }

    IEnumerator MoveWall()
    {
        // Wait 5 seconds before moving
        yield return new WaitForSeconds(waitTime);

        while (true)
        {
            // Move up
            while (transform.position.y <
                   startPosition.y + distance)
            {
                transform.Translate(
                    Vector2.up * speed * Time.deltaTime
                );

                yield return null;
            }

            // Move down
            while (transform.position.y >
                   startPosition.y - distance)
            {
                transform.Translate(
                    Vector2.down * speed * Time.deltaTime
                );

                yield return null;
            }
        }
    }
}