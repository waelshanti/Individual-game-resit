using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthManager : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("Restart Settings")]
    public bool restartOnDeath = true;
    public float restartDelay = 1f;
    public bool useCheckpoints = true;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    private static HealthManager instance;
    private bool isDead = false;
    private float restartTimer = 0f;
    
    // Event for when player respawns
    public static System.Action OnPlayerRespawn;
    
    public static HealthManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<HealthManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("HealthManager");
                    instance = go.AddComponent<HealthManager>();
                }
            }
            return instance;
        }
    }
    
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthPercentage => maxHealth > 0 ? (currentHealth / maxHealth) * 100f : 0f;
    public bool IsDead => isDead;
    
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
        
        InitializeHealth();
    }
    
    void Start()
    {
        // Ensure health is initialized
        if (currentHealth <= 0)
        {
            InitializeHealth();
        }
        
        // Update UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
    }
    
    void Update()
    {
        // Handle restart timer
        if (isDead && restartOnDeath)
        {
            restartTimer += Time.deltaTime;
            if (restartTimer >= restartDelay)
            {
                RestartLevel();
            }
        }
    }
    
    void InitializeHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        restartTimer = 0f;
        
        if (showDebugInfo)
        {
            Debug.Log($"HealthManager: Health initialized to {currentHealth}");
        }
    }
    
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        if (showDebugInfo)
        {
            Debug.Log($"HealthManager: Took {damage} damage. Health: {currentHealth}/{maxHealth}");
        }
        
        // Update UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
        
        // Check for death
        if (currentHealth <= 0f && !isDead)
        {
            Die();
        }
    }
    
    public void Heal(float healAmount)
    {
        if (isDead) return;
        
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        if (showDebugInfo)
        {
            Debug.Log($"HealthManager: Healed {healAmount}. Health: {currentHealth}/{maxHealth}");
        }
        
        // Update UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
    }
    
    public void SetHealth(float health)
    {
        if (isDead) return;
        
        currentHealth = Mathf.Clamp(health, 0f, maxHealth);
        
        if (showDebugInfo)
        {
            Debug.Log($"HealthManager: Health set to {currentHealth}/{maxHealth}");
        }
        
        // Update UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
        
        // Check for death
        if (currentHealth <= 0f && !isDead)
        {
            Die();
        }
    }
    
    public void ResetHealth()
    {
        InitializeHealth();
        
        if (showDebugInfo)
        {
            Debug.Log("HealthManager: Health reset");
        }
        
        // Update UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
    }
    
    void Die()
    {
        isDead = true;
        restartTimer = 0f;
        
        if (showDebugInfo)
        {
            Debug.Log("HealthManager: Player died!");
        }
        
        // Update UI to show death state
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthUI();
        }
        
        // Disable player movement
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }
        
        if (restartOnDeath)
        {
            if (showDebugInfo)
            {
                Debug.Log($"HealthManager: Will restart level in {restartDelay} seconds");
            }
        }
    }
    
    void RestartLevel()
    {
        if (showDebugInfo)
        {
            Debug.Log("HealthManager: Restarting level");
        }
        
        // Reset health before restarting
        InitializeHealth();
        
        // Trigger respawn event
        OnPlayerRespawn?.Invoke();
        
        // Re-enable player controller
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = true;
        }
        
        // Ensure UI is properly reset before scene restart
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RefreshUI();
        }
        
        // Use checkpoint system if available and enabled
        if (useCheckpoints)
        {
            CheckpointManager checkpointManager = CheckpointManager.Instance;
            if (checkpointManager != null && checkpointManager.HasCheckpoint)
            {
                if (showDebugInfo)
                {
                    Debug.Log("HealthManager: Using checkpoint respawn");
                    Debug.Log($"HealthManager: Checkpoint position: {checkpointManager.RespawnPosition}");
                }
                checkpointManager.RespawnPlayer();
                return;
            }
            else
            {
                if (showDebugInfo)
                {
                    Debug.Log("HealthManager: No checkpoint available or checkpoint manager not found");
                }
            }
        }
        
        // Fallback to scene restart if no checkpoint available
        if (showDebugInfo)
        {
            Debug.Log("HealthManager: No checkpoint available, restarting scene");
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    // Public method to manually restart level
    public void RestartLevelImmediate()
    {
        RestartLevel();
    }
    
    // Debug method
    [ContextMenu("Take 25 Damage")]
    public void DebugTakeDamage()
    {
        TakeDamage(25f);
    }
    
    [ContextMenu("Heal 25 Health")]
    public void DebugHeal()
    {
        Heal(25f);
    }
    
    [ContextMenu("Reset Health")]
    public void DebugResetHealth()
    {
        ResetHealth();
    }
}
