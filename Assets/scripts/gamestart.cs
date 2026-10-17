using UnityEngine;

public class gamestart : MonoBehaviour
{
     public GameObject tapToStart;

     public AudioSource tapAudio;

    




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
       Time.timeScale = 0;
    }

    // Update is called once per frame
    public void StartGame()
{

        tapAudio.Play();
        
        tapToStart.SetActive(false);
        Time.timeScale = 1;
            
        
    
    }

      
}
