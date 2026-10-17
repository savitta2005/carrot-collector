
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levelselectcontroller : MonoBehaviour
{
    public Button level2Button;
    public Button level3Button;

    public GameObject level2Lock;
    public GameObject level3Lock;

    void Start()
    {
        Time.timeScale = 1;

        bool level2Unlocked =
            PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;

        bool level3Unlocked =
            PlayerPrefs.GetInt("Level3Unlocked", 0) == 1;

        // Level 2 unlocks after Level 1 is completed
        level2Button.interactable =
            PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;

        // Level 3 unlocks after Level 2 is completed
        level3Button.interactable =
            PlayerPrefs.GetInt("Level3Unlocked", 0) == 1;

        level2Lock.SetActive(!level2Unlocked);
        level3Lock.SetActive(!level3Unlocked);
    }

    public void PlayLevel1()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("game");
    }

    public void PlayLevel2()
    {
        if (PlayerPrefs.GetInt("Level2Unlocked", 0) == 1)
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("game2");
        }
    }

    public void PlayLevel3()
    {
        if (PlayerPrefs.GetInt("Level3Unlocked", 0) == 1)
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("game3");
        }
    }

    public void Home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("home");
    }
}
