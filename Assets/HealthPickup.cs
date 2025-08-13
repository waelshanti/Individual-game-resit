using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Healing Settings")]
    public float healAmount = 25f;
    public bool destroyOnPickup = true;
    public bool canHealAboveMax = false;
    
    [Header("Visual Settings")]
    public Color pickupColor = Color.green;
    public float rotationSpeed = 90f; // Degrees per second
    public float bobSpeed = 2f; // Bobbing frequency
    public float bobHeight = 0.5f; // Bobbing height
    
    [Header("Audio")]
    public AudioClip pickupSound;
    
    private Vector3 startPosition;
    private AudioSource audioSource;
    
    void Start()
    {
        startPosition = transform.position;
        
        // Set the pickup color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = pickupColor;
        }
        
        // Add audio source if we have a sound
        if (pickupSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = pickupSound;
            audioSource.playOnAwake = false;
            audioSource.volume = 0.5f;
        }
    }
    
    void Update()
    {
        // Rotate the pickup
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealPlayer();
        }
    }
    
    void HealPlayer()
    {
        HealthManager healthManager = HealthManager.Instance;
        if (healthManager != null)
        {
            // Check if we can heal (if not healing above max)
            if (!canHealAboveMax && healthManager.CurrentHealth >= healthManager.MaxHealth)
            {
                Debug.Log("HealthPickup: Player is at full health, cannot heal");
                return;
            }
            
            healthManager.Heal(healAmount);
            Debug.Log($"HealthPickup: Healed player for {healAmount} health");
            
            // Play sound
            if (audioSource != null && pickupSound != null)
            {
                audioSource.Play();
            }
            
            // Destroy the pickup
            if (destroyOnPickup)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning("HealthPickup: No HealthManager found!");
        }
    }
    
    // Visual debugging
    void OnDrawGizmos()
    {
        Gizmos.color = pickupColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
    
    // Debug methods
    [ContextMenu("Test Heal")]
    public void TestHeal()
    {
        HealPlayer();
    }
    
    [ContextMenu("Toggle Can Heal Above Max")]
    public void ToggleCanHealAboveMax()
    {
        canHealAboveMax = !canHealAboveMax;
        Debug.Log($"HealthPickup: Can heal above max = {canHealAboveMax}");
    }
}
