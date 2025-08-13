using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelAudioSetup : MonoBehaviour
{
    void Start()
    {
        // Get the current scene name
        string sceneName = SceneManager.GetActiveScene().name;
        
        // Set up audio for this level
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.SetupLevelAudio(sceneName);
            Debug.Log($"LevelAudioSetup: Set up audio for scene: {sceneName}");
        }
        else
        {
            Debug.LogWarning("LevelAudioSetup: No AudioManager found!");
        }
    }
}
