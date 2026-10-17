using UnityEngine; 
 
public class movingland : MonoBehaviour 
{ 
    // Start is called once before the first execution of Update after the MonoBehaviour is create 
    public float speed = 2f; 
    public float distance = 5f; 
 
    public GameObject gameOverTxt; 
 
    Vector3 startPosition; 
 
    void Start() 
    { 
        startPosition = transform.position; 
    } 
 
    void Update() 
    { 
        if (gameOverTxt != null && gameOverTxt.activeSelf) 
        { 
            return; 
        } 
 
 
        float movement = Mathf.PingPong(Time.time * speed, distance); 
 
        transform.position = startPosition + Vector3.right * movement; 
    } 
 
     private void OnCollisionEnter2D(Collision2D collision) 
    { 
        if (collision.gameObject.CompareTag("bunny")) 
        { 
            collision.transform.SetParent(transform); 
        } 
    } 
 
    private void OnCollisionExit2D(Collision2D collision) 
    { 
        if (collision.gameObject.CompareTag("bunny")) 
        { 
            collision.transform.SetParent(null); 
        } 
    } 
}