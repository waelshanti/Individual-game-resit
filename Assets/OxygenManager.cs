using UnityEngine;
using UnityEngine.SceneManagement;

public class OxygenManager : MonoBehaviour
{
    [Header("Oxygen Settings")]
    public int maxOxygen = 100;
    public int currentOxygen = 100;
    public float oxygenDrainRate = 2f; // Oxygen lost per second
    public float oxygenDrainInterval = 1f; // How often to drain oxygen (in seconds)
    
    [Header("Oxygen Pickup Settings")]
    public int oxygenPickupAmount = 25;
    public bool canOxygenAboveMax = false;
    
    [Header("Death Settings")]
    public bool dieWhenOxygenDepleted = true;
    public bool useCheckpoints = true;
    public bool showDebugInfo = true;
    
    private float oxygenDrainTimer = 0f;
    private bool isOxygenDepleted = false;
    
    void Start()
    {
        // Initialize oxygen
        currentOxygen = maxOxygen;
        
        if (showDebugInfo)
        {
            Debug.Log($"OxygenManager: Initialized with {maxOxygen} oxygen");
        }
    }
    
    void Update()
    {
        // Drain oxygen over time
        DrainOxygen();
        
        // Check for oxygen depletion
        if (dieWhenOxygenDepleted && currentOxygen <= 0 && !isOxygenDepleted)
        {
            OxygenDepleted();
        }
    }
    
    void DrainOxygen()
    {
        oxygenDrainTimer += Time.deltaTime;
        
        if (oxygenDrainTimer >= oxygenDrainInterval)
        {
            oxygenDrainTimer = 0f;
            
            if (currentOxygen > 0)
            {
                currentOxygen = Mathf.Max(0, currentOxygen - Mathf.RoundToInt(oxygenDrainRate * oxygenDrainInterval));
                
                if (showDebugInfo && currentOxygen % 10 == 0)
                {
                    Debug.Log($"OxygenManager: Oxygen level: {currentOxygen}/{maxOxygen}");
                }
            }
        }
    }
    
    public void AddOxygen(int amount)
    {
        if (amount <= 0) return;
        
        int oldOxygen = currentOxygen;
        currentOxygen = Mathf.Min(maxOxygen, currentOxygen + amount);
        
        if (showDebugInfo)
        {
            Debug.Log($"OxygenManager: Added {amount} oxygen. {oldOxygen} -> {currentOxygen}");
        }
    }
    
    public void RemoveOxygen(int amount)
    {
        if (amount <= 0) return;
        
        int oldOxygen = currentOxygen;
        currentOxygen = Mathf.Max(0, currentOxygen - amount);
        
        if (showDebugInfo)
        {
            Debug.Log($"OxygenManager: Removed {amount} oxygen. {oldOxygen} -> {currentOxygen}");
        }
    }
    
    public void SetOxygen(int amount)
    {
        int oldOxygen = currentOxygen;
        currentOxygen = Mathf.Clamp(amount, 0, maxOxygen);
        
        if (showDebugInfo)
        {
            Debug.Log($"OxygenManager: Set oxygen to {currentOxygen}. Previous: {oldOxygen}");
        }
    }
    
    public void RestoreOxygen()
    {
        int oldOxygen = currentOxygen;
        currentOxygen = maxOxygen;
        
        if (showDebugInfo)
        {
            Debug.Log($"OxygenManager: Restored oxygen to full. {oldOxygen} -> {currentOxygen}");
        }
    }
    
    void OxygenDepleted()
    {
        isOxygenDepleted = true;
        
        if (showDebugInfo)
        {
            Debug.Log("OxygenManager: Oxygen depleted! Player will die.");
        }
        
        // Find HealthManager and damage the player
        HealthManager healthManager = FindFirstObjectByType<HealthManager>();
        if (healthManager != null)
        {
            healthManager.TakeDamage(healthManager.MaxHealth); // Kill the player
        }
        else
        {
            // Fallback: restart the scene
            if (showDebugInfo)
            {
                Debug.Log("OxygenManager: No HealthManager found, restarting scene");
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
    public void ResetOxygenDepleted()
    {
        isOxygenDepleted = false;
    }
    
    // Public getter methods
    public int GetCurrentOxygen() { return currentOxygen; }
    public int GetMaxOxygen() { return maxOxygen; }
    public float GetOxygenPercent() { return (float)currentOxygen / maxOxygen; }
    public bool IsOxygenDepleted() { return isOxygenDepleted; }
    
    // Oxygen pickup interaction
    public void OnOxygenPickup()
    {
        AddOxygen(oxygenPickupAmount);
    }
}
