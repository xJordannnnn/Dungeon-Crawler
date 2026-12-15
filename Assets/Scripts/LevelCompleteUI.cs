using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text descriptionText;

    //Hides the level completion UI when the game starts
    private void Start()
    {
        levelCompletePanel.SetActive(false);
    }

    //Displays the completion UI and pauses the game
    public void ShowLevelComplete()
    {
        levelCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    //Displays an end of demo message
    public void NextLevel()
    {
        descriptionText.text = "You have reached the end of the demo. More coming soon!";
    }

    //Resumes the game time and returns to the main menu
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
