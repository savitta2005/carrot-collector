using UnityEngine;
using UnityEngine.SceneManagement;
public class gamewin : MonoBehaviour
{
        public GameObject winTxt;

        public GameObject winMenuButton;

        public GameObject nextLevelButton;

        public AudioSource winAudio;

        private bool hasWon = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "bunny" && !hasWon)
        {
            hasWon = true;
           {

            if (winAudio != null)
                winAudio.Play();

            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == "game")
                PlayerPrefs.SetInt("Level2Unlocked", 1);

            else if (currentScene == "game2")
                PlayerPrefs.SetInt("Level3Unlocked", 1);

            else if (currentScene == "game3")
                PlayerPrefs.SetInt("AllLevelsCompleted", 1);

            PlayerPrefs.Save();

            collision.gameObject.SetActive(false);

            winTxt.SetActive(true);
            winMenuButton.SetActive(true);
            nextLevelButton.SetActive(true);
            }

        }
    }
     public void NextLevel()
    {
        Time.timeScale = 1;

        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "game")
        {
            SceneManager.LoadScene("game2");
        }
        else if (currentScene == "game2")
        {
            SceneManager.LoadScene("game3");
        }
        else if (currentScene == "game3")
        {
            SceneManager.LoadScene("home");
        }
    }

     public void home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("home");
    }
    

    public void Menu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("menu");
    }
}

