using UnityEngine;

public class BouncyPlatform : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 15f;
    public float bounceMultiplier = 2.5f;
    public bool useMultiplier = true;
    
    [Header("Visual Effects")]
    public Color bouncyColor = new Color(1f, 0.8f, 0.2f, 1f); // Yellow/orange
    public bool useSpringAnimation = true;
    public float springCompression = 0.3f;
    public float springSpeed = 8f;
    
    [Header("Audio")]
    public AudioClip bounceSound;
    public float volume = 0.7f;
    
    private Vector3 originalScale;
    private Vector3 originalPosition;
    private bool isCompressed = false;
    private float compressionTimer = 0f;
    private AudioSource audioSource;
    
    void Start()
    {
        originalScale = transform.localScale;
        originalPosition = transform.position;
        
        // Set bouncy color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = bouncyColor;
        }
        
        // Add audio source if sound is provided
        if (bounceSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = bounceSound;
            audioSource.volume = volume;
            audioSource.playOnAwake = false;
        }
    }
    
    void Update()
    {
        // Handle spring animation
        if (useSpringAnimation && isCompressed)
        {
            compressionTimer += Time.deltaTime * springSpeed;
            
            if (compressionTimer >= 1f)
            {
                // Reset spring
                transform.localScale = originalScale;
                transform.position = originalPosition;
                isCompressed = false;
                compressionTimer = 0f;
            }
            else
            {
                // Animate spring compression and release
                float compression = Mathf.Sin(compressionTimer * Mathf.PI);
                Vector3 compressedScale = originalScale;
                compressedScale.y *= (1f - springCompression * compression);
                
                Vector3 compressedPosition = originalPosition;
                compressedPosition.y -= (originalScale.y - compressedScale.y) * 0.5f;
                
                transform.localScale = compressedScale;
                transform.position = compressedPosition;
            }
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log($"BouncyPlatform {gameObject.name} bounced player!");
            BouncePlayer(collision.gameObject);
        }
    }
    
    void BouncePlayer(GameObject player)
    {
        // Get player's rigidbody
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            // Calculate bounce force
            float finalBounceForce = useMultiplier ? bounceForce * bounceMultiplier : bounceForce;
            
            // Apply upward force
            Vector3 bounceVelocity = playerRb.linearVelocity;
            bounceVelocity.y = finalBounceForce;
            playerRb.linearVelocity = bounceVelocity;
            
            Debug.Log($"BouncyPlatform applied {finalBounceForce} bounce force to player");
        }
        
        // Play bounce sound
        if (audioSource != null && bounceSound != null)
        {
            audioSource.Play();
        }
        
        // Start spring animation
        if (useSpringAnimation)
        {
            isCompressed = true;
            compressionTimer = 0f;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
        
        // Draw bounce direction
        Gizmos.color = Color.red;
        Vector3 bounceDirection = transform.position + Vector3.up * bounceForce * 0.1f;
        Gizmos.DrawLine(transform.position, bounceDirection);
    }
}
