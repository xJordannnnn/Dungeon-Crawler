using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{

    public void StartGame()
    {
        SceneManager.LoadScene("Scenes/DungeonLayout");
    }

    public void TutorialPage()
    {
        SceneManager.LoadScene("Scenes/TutorialMenu");
    }

    public void ReturnMainPage()
    {
        SceneManager.LoadScene("Scenes/MainMenu");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
 