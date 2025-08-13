using UnityEngine;
using UnityEngine.UI;

public class ForceUICleanup : MonoBehaviour
{
    void Start()
    {
        // Run cleanup immediately
        ForceCleanup();
    }
    
    [ContextMenu("Force Cleanup All UI")]
    public void ForceCleanup()
    {
        Debug.Log("=== FORCE CLEANING ALL UI ===");
        
        // Find ALL UI elements in the scene
        Text[] allTexts = FindObjectsByType<Text>(FindObjectsSortMode.None);
        Debug.Log($"Found {allTexts.Length} Text components");
        
        foreach (Text text in allTexts)
        {
            Debug.Log($"Checking Text: {text.name} - Text: '{text.text}' - Parent: {text.transform.parent?.name}");
            
            // If this text shows coin format (like "0/10", "5/10", etc.)
            if (text.text.Contains("/10") || text.text.Contains("/"))
            {
                // Check if it's NOT created by UIManager
                if (!IsUIManagerCreated(text.transform))
                {
                    Debug.Log($"DESTROYING coin text: {text.name} with text '{text.text}'");
                    DestroyImmediate(text.gameObject);
                }
                else
                {
                    Debug.Log($"Keeping UIManager text: {text.name}");
                }
            }
        }
        
        // Find ALL Image components that might be UI backgrounds
        Image[] allImages = FindObjectsByType<Image>(FindObjectsSortMode.None);
        Debug.Log($"Found {allImages.Length} Image components");
        
        foreach (Image image in allImages)
        {
            // Check if this is a UI background (not a sprite in the world)
            if (image.GetComponent<RectTransform>() != null)
            {
                Debug.Log($"Checking UI Image: {image.name} - Parent: {image.transform.parent?.name}");
                
                // If it's not created by UIManager, destroy it
                if (!IsUIManagerCreated(image.transform))
                {
                    Debug.Log($"DESTROYING UI Image: {image.name}");
                    DestroyImmediate(image.gameObject);
                }
            }
        }
        
        // Find and destroy any CoinManager components that have UI references
        CoinManager[] coinManagers = FindObjectsByType<CoinManager>(FindObjectsSortMode.None);
        Debug.Log($"Found {coinManagers.Length} CoinManager(s)");
        
        foreach (CoinManager manager in coinManagers)
        {
            Debug.Log($"Checking CoinManager: {manager.name}");
            
            // Clear ALL UI references
            manager.coinText = null;
            manager.coinUI = null;
            manager.coinIcon = null;
            
            Debug.Log($"Cleared all UI references from {manager.name}");
        }
        
        // Find any GameObjects with "Coin" in the name that aren't UIManager
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("Coin") && !IsUIManagerCreated(obj.transform))
            {
                Debug.Log($"DESTROYING coin-related object: {obj.name}");
                DestroyImmediate(obj);
            }
        }
        
        Debug.Log("=== FORCE CLEANUP COMPLETE ===");
    }
    
    bool IsUIManagerCreated(Transform obj)
    {
        // Check if this object is created by UIManager
        Transform current = obj;
        while (current != null)
        {
            if (current.name.Contains("UIManager") || 
                current.name.Contains("CoinCounterUI") || 
                current.name.Contains("DoorPromptUI") ||
                current.name.Contains("MainCanvas"))
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }
}
