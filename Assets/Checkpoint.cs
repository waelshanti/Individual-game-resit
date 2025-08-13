using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public bool isActivated = false;
    public bool isActive = true;
    public string checkpointName = "Spiral Checkpoint";
    
    [Header("Visual Settings")]
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;
    public Color activatedColor = Color.blue;
    public bool showGizmos = true;
    
    [Header("UI Settings")]
    public string activationMessage = "Checkpoint Activated!";
    public float messageDuration = 3f;
    
    private Renderer checkpointRenderer;
    private Vector3 respawnPosition;
    private Quaternion respawnRotation;
    
    void Start()
    {
        // Set up visual appearance
        checkpointRenderer = GetComponent<Renderer>();
        if (checkpointRenderer != null)
        {
            checkpointRenderer.material.color = inactiveColor;
        }
        
        // Set respawn position (slightly above the checkpoint)
        respawnPosition = transform.position + Vector3.up * 2f;
        respawnRotation = Quaternion.identity;
        
        // Add trigger collider if it doesn't exist
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isActive && !isActivated)
        {
            ActivateCheckpoint();
        }
    }
    
    void ActivateCheckpoint()
    {
        isActivated = true;
        
        // Update visual appearance
        if (checkpointRenderer != null)
        {
            checkpointRenderer.material.color = activatedColor;
        }
        
        // Register with checkpoint manager
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if (checkpointManager != null)
        {
            checkpointManager.SetCurrentCheckpoint(this);
            Debug.Log($"Checkpoint: Registered with CheckpointManager. Respawn position: {respawnPosition}");
        }
        else
        {
            Debug.LogWarning("Checkpoint: CheckpointManager not found!");
        }
        
        // Show UI message
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowCheckpointMessage(activationMessage, messageDuration);
        }
        
        Debug.Log($"Checkpoint '{checkpointName}' activated at position {transform.position}");
    }
    
    public Vector3 GetRespawnPosition()
    {
        return respawnPosition;
    }
    
    public Quaternion GetRespawnRotation()
    {
        return respawnRotation;
    }
    
    public void SetRespawnPosition(Vector3 position)
    {
        respawnPosition = position;
    }
    
    public void SetRespawnRotation(Quaternion rotation)
    {
        respawnRotation = rotation;
    }
    
    // Visual debugging
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        // Draw checkpoint area
        Gizmos.color = isActivated ? activatedColor : (isActive ? activeColor : inactiveColor);
        Gizmos.DrawWireCube(transform.position, transform.localScale);
        
        // Draw respawn position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(respawnPosition, 0.5f);
        Gizmos.DrawLine(transform.position, respawnPosition);
        
        // Draw checkpoint name
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, checkpointName);
        #endif
    }
    
    // Debug methods
    [ContextMenu("Activate Checkpoint")]
    public void DebugActivate()
    {
        ActivateCheckpoint();
    }
    
    [ContextMenu("Reset Checkpoint")]
    public void DebugReset()
    {
        isActivated = false;
        if (checkpointRenderer != null)
        {
            checkpointRenderer.material.color = inactiveColor;
        }
        Debug.Log($"Checkpoint '{checkpointName}' reset");
    }
}
