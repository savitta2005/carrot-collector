using UnityEngine;
using UnityEngine.SceneManagement;

public class gamecontroller : MonoBehaviour
{
     public void RestartGame()

    {
        Time.timeScale = 1;
        SceneManager.LoadScene(
        SceneManager.GetActiveScene().name);
    }

    public void Menu()
    {
        SceneManager.LoadScene("menu");
    }

    public void home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("home");
    }
}
