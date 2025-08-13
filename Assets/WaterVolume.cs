using UnityEngine;

public class WaterVolume : MonoBehaviour
{
    [Header("Water Settings")]
    public float waterLevel = 0f;
    public bool affectPlayer = true;
    
    private PlayerController playerController;
    
    void Start()
    {
        // Find the player controller in the scene
        playerController = FindFirstObjectByType<PlayerController>();
        
        if (playerController == null)
        {
            Debug.LogWarning("No PlayerController found in scene. Water effects will not work.");
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (!affectPlayer) return;
        
        // Check if the entering object is the player
        if (other.CompareTag("Player") && playerController != null)
        {
            playerController.SetInWater(true);
            Debug.Log("Player entered water");
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (!affectPlayer) return;
        
        // Check if the exiting object is the player
        if (other.CompareTag("Player") && playerController != null)
        {
            playerController.SetInWater(false);
            Debug.Log("Player exited water");
        }
    }
    
    // Alternative method using collision detection
    void OnCollisionEnter(Collision collision)
    {
        if (!affectPlayer) return;
        
        if (collision.gameObject.CompareTag("Player") && playerController != null)
        {
            playerController.SetInWater(true);
            Debug.Log("Player entered water (collision)");
        }
    }
    
    void OnCollisionExit(Collision collision)
    {
        if (!affectPlayer) return;
        
        if (collision.gameObject.CompareTag("Player") && playerController != null)
        {
            playerController.SetInWater(false);
            Debug.Log("Player exited water (collision)");
        }
    }
    
    // Draw gizmos to visualize water volume
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 0.5f, 1f, 0.3f);
        
        if (GetComponent<Collider>() != null)
        {
            Collider col = GetComponent<Collider>();
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(col.bounds.center - transform.position, col.bounds.size);
        }
        else
        {
            Gizmos.DrawCube(transform.position, transform.localScale);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 0.5f, 1f, 0.6f);
        
        if (GetComponent<Collider>() != null)
        {
            Collider col = GetComponent<Collider>();
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(col.bounds.center - transform.position, col.bounds.size);
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }
}
