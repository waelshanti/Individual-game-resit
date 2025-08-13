using UnityEngine;

public class Level2Setup : MonoBehaviour
{
    void Start()
    {
        // Check if we're in Level2
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Level2")
        {
            SetupLevel2Components();
        }
    }
    
    void SetupLevel2Components()
    {
        Debug.Log("Level2Setup: Setting up Level2 components...");
        
        // Create a GameObject to hold all the managers
        GameObject managersGO = GameObject.Find("Level2Managers");
        if (managersGO == null)
        {
            managersGO = new GameObject("Level2Managers");
        }
        
        // Add CoinManager if it doesn't exist
        CoinManager coinManager = FindFirstObjectByType<CoinManager>();
        if (coinManager == null)
        {
            coinManager = managersGO.AddComponent<CoinManager>();
            coinManager.totalCoins = 10;
            coinManager.currentCoins = 0;
            Debug.Log("Level2Setup: Added CoinManager");
        }
        
        // Add HealthManager if it doesn't exist
        HealthManager healthManager = FindFirstObjectByType<HealthManager>();
        if (healthManager == null)
        {
            healthManager = managersGO.AddComponent<HealthManager>();
            healthManager.maxHealth = 100f;
            healthManager.currentHealth = 100f;
            Debug.Log("Level2Setup: Added HealthManager");
        }
        
        // Add O2Manager if it doesn't exist
        O2Manager o2Manager = FindFirstObjectByType<O2Manager>();
        if (o2Manager == null)
        {
            o2Manager = managersGO.AddComponent<O2Manager>();
            o2Manager.maxO2 = 100f;
            o2Manager.currentO2 = 100f;
            o2Manager.o2DrainRate = 2f;
            Debug.Log("Level2Setup: Added O2Manager");
        }
        
        // Add Level2UIManager if it doesn't exist
        Level2UIManager level2UI = FindFirstObjectByType<Level2UIManager>();
        if (level2UI == null)
        {
            level2UI = managersGO.AddComponent<Level2UIManager>();
            Debug.Log("Level2Setup: Added Level2UIManager");
        }
        
        Debug.Log("Level2Setup: Level2 components setup complete!");
    }
}
