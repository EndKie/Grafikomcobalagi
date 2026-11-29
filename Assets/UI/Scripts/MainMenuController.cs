
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject howToPlayPanel;

    [Header("Other Buttons")]
    public GameObject howToPlayButton;

    public void PlayGame()
    {
        SceneManager.LoadScene("GetStarted_Scene");
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        if (howToPlayButton != null)
            howToPlayButton.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        mainMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);

        if (howToPlayButton != null)
            howToPlayButton.SetActive(false);
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        if (howToPlayButton != null)
            howToPlayButton.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
