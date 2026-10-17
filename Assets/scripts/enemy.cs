using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject gameOverTxt;
    public GameObject restartButton;
    public GameObject menuButton;

    public AudioSource gameOverAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
   
   private void OnCollisionEnter2D(Collision2D collision)
    {
      
      if (collision.gameObject.tag == "bunny")
      {
        
         gameOverTxt.SetActive(true);

         restartButton.SetActive(true);

         menuButton.SetActive(true);

          gameOverAudio.Play();

          Destroy(collision.gameObject);
        }
    }
}