using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

 
public class bunny : MonoBehaviour 
{ 
    public float movespeed; 
    public float jumpforce;
    bool grounded = false;

    public GameObject gameOverTxt;
    public GameObject restartButton;

    public GameObject menuButton;

    public AudioSource gameOverAudio;
    public AudioSource jumpAudio;




    public TextMeshProUGUI scoreText;

    int score = 0;
    int jumpCount = 0;
    int maxjumps = 2;
    
 
    float xInput;
     SpriteRenderer sp; 
    Rigidbody2D rb; 
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    private void Awake() 
    { 
        sp=GetComponent<SpriteRenderer>(); 
         
        rb=GetComponent<Rigidbody2D>(); 
    } 

     
  
    // Update is called once per frame 
    void platformMove() 
    { 
      rb.linearVelocity=new Vector2(movespeed*xInput,rb.linearVelocity.y); 
         
    }
    void jump()
    {
       
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * jumpforce, ForceMode2D.Impulse);
    
    jumpAudio.Play();
        jumpCount++;
        
    }
    private void Update() 
    { 
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (jumpCount < maxjumps)
            {
                jump();
            
            }
       
        }
    }


    
    private void FixedUpdate() 
    { 
        xInput=Input.GetAxis("Horizontal"); 

        platformMove();

        Flipbunny(); 

        if (transform.position.y < -10f)
        {
            gameOverTxt.SetActive(true);

            restartButton.SetActive(true);

            menuButton.SetActive(true);

            gameOverAudio.Play();
    
            Destroy(gameObject);

        }
    }
    void Flipbunny() 
    { 
        if (rb.linearVelocity.x <-0.1f) 
        { 
            sp.flipX=true; 
        } 
        else if(rb.linearVelocity.x >0.1f) 
        { 
            sp.flipX=false; 
        } 
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
       if (collision.gameObject.CompareTag("ground"))
       {
          grounded = true;
          jumpCount = 0;
       }

       if (collision.gameObject.CompareTag("enemy") ||
        collision.gameObject.CompareTag("enemy1"))
       {
          gameObject.SetActive(false);
          gameOverTxt.SetActive(true);
          restartButton.SetActive(true);
          menuButton.SetActive(true);

         if (gameOverAudio != null)
         {
            gameOverAudio.Play();
         }

         Time.timeScale = 0;
        }
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
      if (collision.gameObject.tag == "carrot")
      {
        score++;

        scoreText.text = score.ToString();

        Destroy(collision.gameObject);
      }

      
    }
    
}



 
