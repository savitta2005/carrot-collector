using UnityEngine;

public class movingenemy : MonoBehaviour
{
    public float speed = 2f;
    public Transform leftPoint;
    public Transform rightPoint;
    
    bool movingRight = true;
   

    void Update()
    {
        if (movingRight)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                rightPoint.position,
                speed * Time.deltaTime
            );

            if (transform.position.x >= rightPoint.position.x)
            {
                movingRight = false;
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                leftPoint.position,
                speed * Time.deltaTime
            );

            if (transform.position.x <= leftPoint.position.x)
            {
                movingRight = true;
            }
        }
    }

    
    

}
