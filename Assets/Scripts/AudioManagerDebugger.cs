using UnityEngine;

public class AudioManagerDebugger : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== AudioManager Debug Info ===");
        
        // Check if AudioManager exists in scene
        AudioManager[] audioManagers = FindObjectsOfType<AudioManager>();
        Debug.Log($"Found {audioManagers.Length} AudioManager(s) in scene");
        
        foreach (AudioManager am in audioManagers)
        {
            Debug.Log($"AudioManager: {am.name}, Instance: {am == AudioManager.Instance}");
        }
        
        // Check singleton instance
        AudioManager instance = AudioManager.Instance;
        if (instance != null)
        {
            Debug.Log($"AudioManager.Instance found: {instance.name}");
            Debug.Log($"Audio enabled: {instance.enableAudio}");
            Debug.Log($"Music muted: {instance.muteMusic}");
            Debug.Log($"Master volume: {instance.masterVolume}");
            Debug.Log($"Music volume: {instance.musicVolume}");
            
            // Check if main menu music is assigned
            if (instance.mainMenuMusic != null)
            {
                Debug.Log($"Main menu music assigned: {instance.mainMenuMusic.name}");
            }
            else
            {
                Debug.LogWarning("Main menu music is NOT assigned!");
            }
        }
        else
        {
            Debug.LogError("AudioManager.Instance is null!");
        }
        
        Debug.Log("=== End AudioManager Debug Info ===");
    }
    
    [ContextMenu("Test Main Menu Music")]
    public void TestMainMenuMusic()
    {
        AudioManager instance = AudioManager.Instance;
        if (instance != null)
        {
            Debug.Log("Testing main menu music...");
            instance.PlayMusic("MainMenuMusic");
        }
        else
        {
            Debug.LogError("No AudioManager instance found!");
        }
    }
    
    [ContextMenu("Test Level1 Music")]
    public void TestLevel1Music()
    {
        AudioManager instance = AudioManager.Instance;
        if (instance != null)
        {
            Debug.Log("Testing level1 music...");
            instance.PlayMusic("Level1Music");
        }
        else
        {
            Debug.LogError("No AudioManager instance found!");
        }
    }
}
