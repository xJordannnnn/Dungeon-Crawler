using System.ComponentModel;
using UnityEngine;

public class PauseMainMenu : MonoBehaviour
{

    public GameObject mainmenuContainer;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            mainmenuContainer.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void ResumeButton()
    {
        mainmenuContainer.SetActive(false);
        Time.timeScale = 1;
    }

    public void MainMenuButton()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/MainMenu");
    }

    public void ResetButton()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/DungeonLayout");
    }
}
