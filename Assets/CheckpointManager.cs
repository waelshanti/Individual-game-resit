using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public bool useCheckpoints = true;
    public Vector3 defaultRespawnPosition = Vector3.zero;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    private static CheckpointManager instance;
    private Checkpoint currentCheckpoint;
    private Vector3 lastCheckpointPosition;
    private Quaternion lastCheckpointRotation;
    
    public static CheckpointManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<CheckpointManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("CheckpointManager");
                    instance = go.AddComponent<CheckpointManager>();
                }
            }
            return instance;
        }
    }
    
    public Checkpoint CurrentCheckpoint => currentCheckpoint;
    public bool HasCheckpoint => currentCheckpoint != null;
    public Vector3 RespawnPosition => HasCheckpoint ? currentCheckpoint.GetRespawnPosition() : defaultRespawnPosition;
    public Quaternion RespawnRotation => HasCheckpoint ? currentCheckpoint.GetRespawnRotation() : Quaternion.identity;
    
    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        // Set default respawn position to player's starting position
        if (defaultRespawnPosition == Vector3.zero)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                defaultRespawnPosition = player.transform.position;
            }
        }
        
        lastCheckpointPosition = defaultRespawnPosition;
        lastCheckpointRotation = Quaternion.identity;
    }
    
    void Start()
    {
        if (showDebugInfo)
        {
            Debug.Log("CheckpointManager: Initialized");
        }
    }
    
    public void SetCurrentCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == null) return;
        
        currentCheckpoint = checkpoint;
        lastCheckpointPosition = checkpoint.GetRespawnPosition();
        lastCheckpointRotation = checkpoint.GetRespawnRotation();
        
        if (showDebugInfo)
        {
            Debug.Log($"CheckpointManager: Set checkpoint '{checkpoint.checkpointName}' at position {lastCheckpointPosition}");
            Debug.Log($"CheckpointManager: Current checkpoint respawn position: {RespawnPosition}");
        }
    }
    
    public void RespawnPlayer()
    {
        if (!useCheckpoints)
        {
            Debug.LogWarning("CheckpointManager: Checkpoints are disabled");
            return;
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("CheckpointManager: No player found to respawn");
            return;
        }
        
        // Get respawn position
        Vector3 respawnPos = HasCheckpoint ? currentCheckpoint.GetRespawnPosition() : defaultRespawnPosition;
        Quaternion respawnRot = HasCheckpoint ? currentCheckpoint.GetRespawnRotation() : Quaternion.identity;
        
        // Move player to respawn position
        player.transform.position = respawnPos;
        player.transform.rotation = respawnRot;
        
        // Ensure player is properly positioned (in case of physics issues)
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            // Force the controller to update its position
            controller.enabled = false;
            controller.enabled = true;
            
            // Reset any movement velocity
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                // Re-enable player controller
                playerController.enabled = true;
            }
        }
        
        if (showDebugInfo)
        {
            string checkpointName = HasCheckpoint ? currentCheckpoint.checkpointName : "Default";
            Debug.Log($"CheckpointManager: Respawned player at checkpoint '{checkpointName}' - Position: {respawnPos}");
            Debug.Log($"CheckpointManager: Player final position: {player.transform.position}");
        }
    }
    
    public void ResetCheckpoints()
    {
        currentCheckpoint = null;
        lastCheckpointPosition = defaultRespawnPosition;
        lastCheckpointRotation = Quaternion.identity;
        
        // Reset all checkpoints in the scene
        Checkpoint[] checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
        foreach (Checkpoint checkpoint in checkpoints)
        {
            checkpoint.isActivated = false;
            Renderer renderer = checkpoint.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = checkpoint.inactiveColor;
            }
        }
        
        if (showDebugInfo)
        {
            Debug.Log("CheckpointManager: All checkpoints reset");
        }
    }
    
    public void SetDefaultRespawnPosition(Vector3 position)
    {
        defaultRespawnPosition = position;
        if (showDebugInfo)
        {
            Debug.Log($"CheckpointManager: Default respawn position set to {position}");
        }
    }
    
    // Debug methods
    [ContextMenu("Respawn Player")]
    public void DebugRespawnPlayer()
    {
        RespawnPlayer();
    }
    
    [ContextMenu("Reset All Checkpoints")]
    public void DebugResetCheckpoints()
    {
        ResetCheckpoints();
    }
    
    [ContextMenu("Show Checkpoint Info")]
    public void DebugShowInfo()
    {
        Debug.Log("=== CheckpointManager Debug Info ===");
        Debug.Log($"Use Checkpoints: {useCheckpoints}");
        Debug.Log($"Has Checkpoint: {HasCheckpoint}");
        Debug.Log($"Current Checkpoint: {(currentCheckpoint != null ? currentCheckpoint.checkpointName : "None")}");
        Debug.Log($"Respawn Position: {RespawnPosition}");
        Debug.Log($"Default Respawn Position: {defaultRespawnPosition}");
        Debug.Log("====================================");
    }
}
