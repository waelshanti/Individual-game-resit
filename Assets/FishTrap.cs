using UnityEngine;

public class FishTrap : MonoBehaviour
{
    [Header("Fish Settings")]
    public float damageAmount = 50f;
    public float movementSpeed = 2f;
    public float movementRange = 1f;
    public float rotationSpeed = 45f;
    
    [Header("Visual Settings")]
    public Color fishColor = new Color(0.8f, 0.2f, 0.2f); // Dark red
    public bool showGizmos = true;
    
    [Header("Movement Pattern")]
    public bool useCircularMovement = true;
    public bool useVerticalMovement = true;
    public float verticalMovementSpeed = 1f;
    public float verticalMovementRange = 0.5f;
    
    private Vector3 startPosition;
    private float movementTimer = 0f;
    private float verticalTimer = 0f;
    
    void Start()
    {
        startPosition = transform.position;
        
        // Set the fish color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = fishColor;
        }
        
        // Add a collider if it doesn't exist
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1f, 1f, 1f);
        }
    }
    
    void Update()
    {
        HandleMovement();
        HandleRotation();
    }
    
    void HandleMovement()
    {
        movementTimer += Time.deltaTime * movementSpeed;
        verticalTimer += Time.deltaTime * verticalMovementSpeed;
        
        Vector3 newPosition = startPosition;
        
        // Circular movement
        if (useCircularMovement)
        {
            float xOffset = Mathf.Sin(movementTimer) * movementRange;
            float zOffset = Mathf.Cos(movementTimer) * movementRange;
            newPosition += new Vector3(xOffset, 0, zOffset);
        }
        
        // Vertical movement
        if (useVerticalMovement)
        {
            float yOffset = Mathf.Sin(verticalTimer) * verticalMovementRange;
            newPosition.y += yOffset;
        }
        
        transform.position = newPosition;
    }
    
    void HandleRotation()
    {
        // Rotate the fish to face movement direction
        if (useCircularMovement)
        {
            Vector3 movementDirection = new Vector3(
                Mathf.Cos(movementTimer) * movementSpeed,
                0,
                -Mathf.Sin(movementTimer) * movementSpeed
            );
            
            if (movementDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
        else
        {
            // Simple rotation if not using circular movement
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DamagePlayer();
        }
    }
    
    void DamagePlayer()
    {
        HealthManager healthManager = HealthManager.Instance;
        if (healthManager != null)
        {
            healthManager.TakeDamage(damageAmount);
            Debug.Log($"FishTrap: Dealt {damageAmount} damage to player");
            
            // Add some visual feedback
            StartCoroutine(FlashRed());
        }
        else
        {
            Debug.LogWarning("FishTrap: No HealthManager found!");
        }
    }
    
    System.Collections.IEnumerator FlashRed()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Color originalColor = renderer.material.color;
            renderer.material.color = Color.white;
            
            yield return new WaitForSeconds(0.1f);
            
            renderer.material.color = originalColor;
        }
    }
    
    // Visual debugging
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Gizmos.color = fishColor;
        
        // Draw the fish shape
        Vector3 position = Application.isPlaying ? startPosition : transform.position;
        
        // Draw fish body
        Gizmos.DrawWireCube(position, new Vector3(1f, 0.5f, 2f));
        
        // Draw movement range
        if (useCircularMovement)
        {
            Gizmos.color = new Color(fishColor.r, fishColor.g, fishColor.b, 0.3f);
            Gizmos.DrawWireSphere(position, movementRange);
        }
        
        // Draw vertical movement range
        if (useVerticalMovement)
        {
            Gizmos.color = new Color(fishColor.r, fishColor.g, fishColor.b, 0.3f);
            Gizmos.DrawLine(
                position + Vector3.up * verticalMovementRange,
                position - Vector3.up * verticalMovementRange
            );
        }
    }
    
    // Debug methods
    [ContextMenu("Test Damage")]
    public void TestDamage()
    {
        DamagePlayer();
    }
    
    [ContextMenu("Toggle Circular Movement")]
    public void ToggleCircularMovement()
    {
        useCircularMovement = !useCircularMovement;
        Debug.Log($"FishTrap: Circular movement = {useCircularMovement}");
    }
    
    [ContextMenu("Toggle Vertical Movement")]
    public void ToggleVerticalMovement()
    {
        useVerticalMovement = !useVerticalMovement;
        Debug.Log($"FishTrap: Vertical movement = {useVerticalMovement}");
    }
}
