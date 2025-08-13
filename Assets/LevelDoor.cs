using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class LevelDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public string nextSceneName = "";
    public bool useSceneIndex = false;
    public int nextSceneIndex = 0;
    public float interactionDistance = 2f;
    public KeyCode interactKey = KeyCode.E;
    
    [Header("Win Condition")]
    public int requiredCoins = 10;
    
    [Header("Visual Feedback")]
    public Color normalColor = new Color(0.8f, 0.6f, 0.2f);
    public Color highlightColor = new Color(1f, 0.8f, 0.4f);
    public Color lockedColor = new Color(0.5f, 0.3f, 0.1f); // Darker color when locked
    public bool showInteractionPrompt = true;
    
    private Renderer doorRenderer;
    private bool playerInRange = false;
    private PlayerController playerController;
    private CoinManager coinManager;
    private bool canInteract = false;
    
    void Start()
    {
        doorRenderer = GetComponent<Renderer>();
        if (doorRenderer != null)
        {
            doorRenderer.material.color = lockedColor; // Start locked
        }
        
        // Find player controller and coin manager
        playerController = FindFirstObjectByType<PlayerController>();
        coinManager = FindFirstObjectByType<CoinManager>();
        
        if (coinManager == null)
        {
            Debug.LogWarning("No CoinManager found! Door will be permanently locked.");
        }
        
        // Ensure door has a trigger collider
        SetupTriggerCollider();
    }
    
    void SetupTriggerCollider()
    {
        // Check if we already have a trigger collider
        Collider[] colliders = GetComponents<Collider>();
        bool hasTrigger = false;
        
        foreach (Collider col in colliders)
        {
            if (col.isTrigger)
            {
                hasTrigger = true;
                break;
            }
        }
        
        if (!hasTrigger)
        {
            // Add a trigger collider for interaction
            BoxCollider triggerCollider = gameObject.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = new Vector3(2f, 3f, 2f); // Slightly larger than the door
            Debug.Log($"Added trigger collider to {gameObject.name}");
        }
        else
        {
            Debug.Log($"Door {gameObject.name} already has a trigger collider");
        }
    }
    
    void Update()
    {
        // Check if player has enough coins
        CheckWinCondition();
        
        if (playerInRange && canInteract && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
    }
    
    void CheckWinCondition()
    {
        if (coinManager != null)
        {
            bool hasEnoughCoins = coinManager.currentCoins >= requiredCoins;
            
            if (hasEnoughCoins && !canInteract)
            {
                // Player just collected enough coins
                canInteract = true;
                if (doorRenderer != null)
                {
                    doorRenderer.material.color = normalColor;
                }
                Debug.Log($"Win condition met! You have {coinManager.currentCoins}/{requiredCoins} coins. Door is now unlocked!");
            }
            else if (!hasEnoughCoins && canInteract)
            {
                // Player lost coins somehow
                canInteract = false;
                if (doorRenderer != null)
                {
                    doorRenderer.sharedMaterial.color = lockedColor;
                }
                Debug.Log($"Win condition lost! You have {coinManager.currentCoins}/{requiredCoins} coins. Door is locked again.");
            }
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"LevelDoor: Trigger entered by {other.name} (Tag: {other.tag})");
        
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log($"LevelDoor: Player entered range! CanInteract: {canInteract}");
            
            if (canInteract)
            {
                if (doorRenderer != null)
                {
                    doorRenderer.material.color = highlightColor;
                }
                Debug.Log($"Press E to enter the door and complete the level! You have {coinManager?.currentCoins ?? 0}/{requiredCoins} coins.");
            }
            else
            {
                if (doorRenderer != null)
                {
                    doorRenderer.material.color = lockedColor;
                }
                Debug.Log($"Door is locked! You need {requiredCoins} coins to unlock it. You have {coinManager?.currentCoins ?? 0} coins.");
            }
        }
        else
        {
            Debug.Log($"LevelDoor: Non-player object entered trigger: {other.name} (Tag: {other.tag})");
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        Debug.Log($"LevelDoor: Trigger exited by {other.name} (Tag: {other.tag})");
        
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log($"LevelDoor: Player left range!");
            
            if (doorRenderer != null)
            {
                // Return to appropriate color based on unlock status
                doorRenderer.material.color = canInteract ? normalColor : lockedColor;
            }
        }
    }
    
    void LoadNextLevel()
    {
        Debug.Log("Level Complete! Loading next level...");
        
        // Play door opening sound
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.PlaySFX("DoorOpen");
        }
        
        if (useSceneIndex)
        {
            // Load by scene index
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("Scene index out of range. Loading scene 0.");
                SceneManager.LoadScene(0);
            }
        }
        else if (!string.IsNullOrEmpty(nextSceneName))
        {
            // Load by scene name
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // Default: reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
    void LoadNextLevelDirect()
    {
        if (useSceneIndex)
        {
            // Load by scene index
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("Scene index out of range. Loading scene 0.");
                SceneManager.LoadScene(0);
            }
        }
        else if (!string.IsNullOrEmpty(nextSceneName))
        {
            // Load by scene name
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // Default: reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
    // Alternative interaction method using distance check
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
    
    // Public method to manually trigger level completion
    public void CompleteLevel()
    {
        LoadNextLevel();
    }
    
    // Public methods for UI prompt
    public bool IsPlayerInRange()
    {
        return playerInRange;
    }
    
    public bool CanInteract()
    {
        return canInteract;
    }
    
    public int GetCurrentCoins()
    {
        return coinManager != null ? coinManager.currentCoins : 0;
    }
    
    public int GetRequiredCoins()
    {
        return requiredCoins;
    }
    
    [ContextMenu("Set Next Scene to Level2")]
    public void SetNextSceneToLevel2()
    {
        nextSceneName = "Level2";
        useSceneIndex = false;
        Debug.Log("LevelDoor: Next scene set to Level2");
    }
    
    [ContextMenu("Set Next Scene to Level1")]
    public void SetNextSceneToLevel1()
    {
        nextSceneName = "Level1";
        useSceneIndex = false;
        Debug.Log("LevelDoor: Next scene set to Level1");
    }
    
    [ContextMenu("Test Load Next Level")]
    public void TestLoadNextLevel()
    {
        Debug.Log($"LevelDoor: Testing load next level - Scene: {nextSceneName}, UseIndex: {useSceneIndex}, Index: {nextSceneIndex}");
        LoadNextLevel();
    }
}
