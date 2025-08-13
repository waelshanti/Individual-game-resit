using UnityEngine;

public class Dolphin : MonoBehaviour
{
    [Header("Dolphin Settings")]
    public float patrolRadius = 15f;
    public float swimSpeed = 3f;
    public float rotationSpeed = 2f;
    public float heightVariation = 2f;
    public float bobSpeed = 1f;
    public float bobHeight = 0.5f;
    
    [Header("Visual Effects")]
    public Color dolphinColor = new Color(0.7f, 0.8f, 0.9f, 1f);
    public bool useSmoothMovement = true;
    public bool addTrailEffect = true;
    
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float bobTimer = 0f;
    private TrailRenderer trailRenderer;
    
    void Start()
    {
        startPosition = transform.position;
        SetNewTargetPosition();
        
        // Set dolphin color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = dolphinColor;
        }
        
        // Add trail effect if enabled
        if (addTrailEffect)
        {
            AddTrailEffect();
        }
        
        Debug.Log($"Dolphin {gameObject.name} initialized - peaceful swimming mode");
    }
    
    void Update()
    {
        // Swim towards target position
        SwimToTarget();
        
        // Bob up and down
        BobUpAndDown();
        
        // Check if we've reached the target
        if (Vector3.Distance(transform.position, targetPosition) < 1f)
        {
            SetNewTargetPosition();
        }
    }
    
    void SwimToTarget()
    {
        if (useSmoothMovement)
        {
            // Smooth movement towards target
            Vector3 direction = (targetPosition - transform.position).normalized;
            transform.position += direction * swimSpeed * Time.deltaTime;
            
            // Smooth rotation towards movement direction
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            // Direct movement
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, swimSpeed * Time.deltaTime);
            transform.LookAt(targetPosition);
        }
    }
    
    void BobUpAndDown()
    {
        bobTimer += Time.deltaTime * bobSpeed;
        float bobOffset = Mathf.Sin(bobTimer) * bobHeight;
        
        Vector3 currentPos = transform.position;
        currentPos.y = startPosition.y + bobOffset;
        transform.position = currentPos;
    }
    
    void SetNewTargetPosition()
    {
        // Generate a random position within the patrol radius
        Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
        float randomHeight = Random.Range(-heightVariation, heightVariation);
        
        targetPosition = startPosition + new Vector3(randomCircle.x, randomHeight, randomCircle.y);
        
        Debug.Log($"Dolphin {gameObject.name} swimming to new target: {targetPosition}");
    }
    
    void AddTrailEffect()
    {
        trailRenderer = gameObject.AddComponent<TrailRenderer>();
        trailRenderer.time = 1f;
        trailRenderer.startWidth = 0.1f;
        trailRenderer.endWidth = 0.01f;
        trailRenderer.material = new Material(Shader.Find("Sprites/Default"));
        trailRenderer.startColor = new Color(0.7f, 0.8f, 0.9f, 0.5f);
        trailRenderer.endColor = new Color(0.7f, 0.8f, 0.9f, 0f);
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw patrol area
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
        
        // Draw target position
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(targetPosition, 0.5f);
        
        // Draw line to target
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, targetPosition);
    }
    
    // Peaceful interaction - no damage to player
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Dolphin {gameObject.name} encountered player - friendly interaction!");
            // Could add friendly sound effect or visual feedback here
        }
    }
}
