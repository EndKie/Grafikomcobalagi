
using UnityEngine;

public class SettingsController : MonoBehaviour
{
    [Header("Reference")]
    public MainMenuController mainMenuController;
    public GameObject pausePanel;
    public SettingsAudioController settingsAudioController;

    // Tombol YES: simpan volume lalu tutup Settings
    public void SaveAndCloseSettings()
    {
        if (settingsAudioController != null)
        {
            settingsAudioController.SaveSettings();
            CloseSettings();
        }
        else
        {
            Debug.LogError("SettingsAudioController belum dihubungkan!");
        }
    }

    // Tombol X: batalkan perubahan volume lalu tutup Settings
    public void CancelAndCloseSettings()
    {
        if (settingsAudioController != null)
        {
            settingsAudioController.CancelSettings();
            CloseSettings();
        }
        else
        {
            Debug.LogError("SettingsAudioController belum dihubungkan!");
        }
    }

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
