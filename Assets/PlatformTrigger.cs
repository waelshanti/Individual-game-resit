using UnityEngine;

public class PlatformTrigger : MonoBehaviour
{
    public Platform parentPlatform;
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger entered on {gameObject.name} with {other.gameObject.name} (Tag: {other.gameObject.tag})");
        
        // Check if it's the player by tag or PlayerController component
        bool isPlayer = other.gameObject.CompareTag("Player") || other.gameObject.GetComponent<PlayerController>() != null;
        
        if (isPlayer && parentPlatform != null)
        {
            Debug.Log($"Player entered trigger on {parentPlatform.gameObject.name} - isBreakable: {parentPlatform.isBreakable}, isCurrentlyBroken: {parentPlatform.isCurrentlyBroken}");
            
            if (parentPlatform.isBreakable && !parentPlatform.isCurrentlyBroken)
            {
                Debug.Log($"Starting disappear sequence for {parentPlatform.gameObject.name} via trigger");
                // Start disappearing sequence
                parentPlatform.StartCoroutine(parentPlatform.DisappearAndReappear());
            }
            else if (parentPlatform.isBreakable && parentPlatform.isCurrentlyBroken)
            {
                Debug.Log($"Platform {parentPlatform.gameObject.name} is already broken, ignoring trigger");
            }
            else if (!parentPlatform.isBreakable)
            {
                Debug.Log($"Platform {parentPlatform.gameObject.name} is not breakable");
            }
        }
    }
}
