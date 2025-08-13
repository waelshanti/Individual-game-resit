using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button startGameButton;
    public Button quitButton;
    public Button settingsButton;

    [Header("Audio")]
    [Tooltip("Optional: AudioManager reference. If not assigned, will use singleton instance.")]
    public AudioManager audioManager;

    void Start()
    {
        // Validate button assignments
        if (startGameButton == null)
        {
            Debug.LogWarning("MainMenu: Start Game button not assigned!");
        }
        else
        {
            startGameButton.onClick.AddListener(StartGame);
        }

        if (quitButton == null)
        {
            Debug.LogWarning("MainMenu: Quit button not assigned!");
        }
        else
        {
            quitButton.onClick.AddListener(QuitGame);
        }

        if (settingsButton == null)
        {
            Debug.LogWarning("MainMenu: Settings button not assigned!");
        }
        else
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }

        // Play main menu music if audio manager exists
        AudioManager audioMgr = audioManager != null ? audioManager : AudioManager.Instance;
        if (audioMgr != null)
        {
            audioMgr.SetupLevelAudio("MainMenu");
        }

        // Set the first button as selected for keyboard/gamepad navigation
        if (startGameButton != null)
        {
            startGameButton.Select();
        }
    }

    public void StartGame()
    {
        Debug.Log("Starting game...");
        
        // Load Level 1 scene
        try
        {
            SceneManager.LoadScene("Level1");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to load Level1 scene: " + e.Message);
            // Fallback: try loading by build index
            SceneManager.LoadScene(1);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        
        // Quit the application
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void OpenSettings()
    {
        Debug.Log("Opening settings...");
        // TODO: Implement settings functionality
        // This could open a settings panel or load a settings scene
    }
}
