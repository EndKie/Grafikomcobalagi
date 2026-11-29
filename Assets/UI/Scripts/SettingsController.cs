using UnityEngine;

public class SettingsController : MonoBehaviour
{
    [Header("Reference")]
    public MainMenuController mainMenuController;
    public GameObject pausePanel;

    public void CloseSettings()
    {
        if (mainMenuController != null)
        {
            mainMenuController.BackToMainMenu();
            return;
        }

        if (pausePanel != null)
        {
            gameObject.SetActive(false);
            pausePanel.SetActive(true);
            return;
        }

        Debug.LogError("Referensi MainMenuController dan PausePanel belum dihubungkan!");
    }
}
