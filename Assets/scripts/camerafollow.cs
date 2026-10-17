using UnityEngine;

public class camerafollow : MonoBehaviour
{

     public GameObject bunny;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (bunny != null)
        {
            transform.position = new Vector3(
                bunny.transform.position.x,
                transform.position.y,
                transform.position.z
            );
        }
    }
}
