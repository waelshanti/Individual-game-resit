using UnityEngine;

public class Shark : MonoBehaviour
{
    [Header("Shark Settings")]
    public float damageAmount = 75f;
    public float detectionRange = 8f;
    public float attackRange = 2f;
    public float chaseSpeed = 6f;
    public float patrolSpeed = 2f;
    public float rotationSpeed = 120f;
    
    [Header("Movement Settings")]
    public float patrolRadius = 5f;
    public bool useCircularPatrol = true;
    public float verticalMovementRange = 0.5f;
    public float verticalMovementSpeed = 0.5f;
    
    [Header("Retreat Settings")]
    public float retreatSpeed = 8f;
    public float retreatDistance = 4f;
    public float retreatDuration = 2f;
    
    [Header("Visual Settings")]
    public Color sharkColor = new Color(0.3f, 0.3f, 0.4f); // Dark blue-gray
    public bool showGizmos = true;
    
    [Header("Audio")]
    public AudioClip sharkBiteSound;
    public AudioClip sharkChaseSound;
    
    private Transform player;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float verticalTimer = 0f;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    private float attackCooldown = 1.5f;
    private float lastPatrolChangeTime = 0f;
    private float patrolChangeDelay = 3f; // Time between patrol target changes
    private AudioSource audioSource;
    
    // Retreat variables
    private Vector3 retreatTarget;
    private float retreatStartTime;
    private bool isRetreating = false;
    
    // States
    private enum SharkState { Patrolling, Chasing, Attacking, Retreating, Returning }
    private SharkState currentState = SharkState.Patrolling;
    
    void Start()
    {
        startPosition = transform.position;
        targetPosition = GetRandomPatrolPosition();
        
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        
        // Set shark color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = sharkColor;
        }
        
        // Add collider if it doesn't exist
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(2f, 1f, 3f);
        }
        
        // Setup audio
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = 0.6f;
        audioSource.spatialBlend = 1f; // 3D sound
    }
    
    void Update()
    {
        if (player == null)
        {
            // Try to find player again
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            return;
        }
        
        UpdateState();
        HandleMovement();
        HandleRotation();
    }
    
    void UpdateState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        switch (currentState)
        {
            case SharkState.Patrolling:
                if (distanceToPlayer <= detectionRange)
                {
                    currentState = SharkState.Chasing;
                    Debug.Log("Shark: Player detected! Starting chase!");
                    
                    // Play chase sound
                    if (audioSource != null && sharkChaseSound != null)
                    {
                        audioSource.PlayOneShot(sharkChaseSound);
                    }
                }
                break;
                
            case SharkState.Chasing:
                if (distanceToPlayer <= attackRange)
                {
                    currentState = SharkState.Attacking;
                    isAttacking = true;
                    Debug.Log("Shark: In attack range!");
                }
                else if (distanceToPlayer > detectionRange * 1.5f)
                {
                    currentState = SharkState.Returning;
                    Debug.Log("Shark: Lost player, returning to patrol");
                }
                break;
                
            case SharkState.Attacking:
                if (distanceToPlayer > attackRange)
                {
                    currentState = SharkState.Chasing;
                    isAttacking = false;
                }
                break;
                
            case SharkState.Retreating:
                // Check if retreat duration has passed or we've reached retreat distance
                float retreatTimeElapsed = Time.time - retreatStartTime;
                float distanceFromPlayer = Vector3.Distance(transform.position, player.position);
                
                if (retreatTimeElapsed >= retreatDuration || distanceFromPlayer >= retreatDistance)
                {
                    // Check if player is still in detection range
                    if (distanceToPlayer <= detectionRange)
                    {
                        currentState = SharkState.Chasing;
                        Debug.Log("Shark: Retreat complete, resuming chase!");
                    }
                    else
                    {
                        currentState = SharkState.Returning;
                        Debug.Log("Shark: Retreat complete, returning to patrol");
                    }
                    isRetreating = false;
                }
                break;
                
            case SharkState.Returning:
                float distanceToStart = Vector3.Distance(transform.position, startPosition);
                if (distanceToStart < 2f)
                {
                    currentState = SharkState.Patrolling;
                    targetPosition = GetRandomPatrolPosition();
                    Debug.Log("Shark: Returned to patrol area");
                }
                else if (distanceToPlayer <= detectionRange)
                {
                    currentState = SharkState.Chasing;
                    Debug.Log("Shark: Player detected again!");
                }
                break;
        }
    }
    
    void HandleMovement()
    {
        Vector3 newPosition = transform.position;
        
        switch (currentState)
        {
            case SharkState.Patrolling:
                // Move towards patrol target
                Vector3 directionToTarget = (targetPosition - transform.position).normalized;
                newPosition += directionToTarget * patrolSpeed * Time.deltaTime;
                
                // Check if reached target or enough time has passed
                if (Vector3.Distance(transform.position, targetPosition) < 1f || 
                    Time.time - lastPatrolChangeTime > patrolChangeDelay)
                {
                    targetPosition = GetRandomPatrolPosition();
                    lastPatrolChangeTime = Time.time;
                }
                break;
                
            case SharkState.Chasing:
                // Chase player
                Vector3 directionToPlayer = (player.position - transform.position).normalized;
                newPosition += directionToPlayer * chaseSpeed * Time.deltaTime;
                break;
                
            case SharkState.Attacking:
                // Continue towards player but slower
                Vector3 attackDirection = (player.position - transform.position).normalized;
                newPosition += attackDirection * chaseSpeed * 0.5f * Time.deltaTime;
                break;
                
            case SharkState.Retreating:
                // Move away from player towards retreat target
                Vector3 directionToRetreat = (retreatTarget - transform.position).normalized;
                newPosition += directionToRetreat * retreatSpeed * Time.deltaTime;
                break;
                
            case SharkState.Returning:
                // Return to start position
                Vector3 directionToStart = (startPosition - transform.position).normalized;
                newPosition += directionToStart * patrolSpeed * Time.deltaTime;
                break;
        }
        
        // Add subtle vertical movement only during patrol
        if (currentState == SharkState.Patrolling)
        {
            verticalTimer += Time.deltaTime * verticalMovementSpeed;
            float verticalOffset = Mathf.Sin(verticalTimer) * verticalMovementRange;
            newPosition.y = startPosition.y + verticalOffset;
        }
        else
        {
            // During chase/attack/retreat, maintain consistent height
            newPosition.y = startPosition.y;
        }
        
        transform.position = newPosition;
    }
    
    void HandleRotation()
    {
        Vector3 targetDirection = Vector3.zero;
        float currentRotationSpeed = rotationSpeed;
        
        switch (currentState)
        {
            case SharkState.Patrolling:
                targetDirection = (targetPosition - transform.position).normalized;
                currentRotationSpeed = rotationSpeed * 0.5f; // Slower rotation during patrol
                break;
            case SharkState.Chasing:
                targetDirection = (player.position - transform.position).normalized;
                currentRotationSpeed = rotationSpeed * 1.5f; // Faster rotation when chasing
                break;
            case SharkState.Attacking:
                targetDirection = (player.position - transform.position).normalized;
                currentRotationSpeed = rotationSpeed * 2f; // Very fast rotation when attacking
                break;
            case SharkState.Retreating:
                targetDirection = (retreatTarget - transform.position).normalized;
                currentRotationSpeed = rotationSpeed * 1.2f; // Fast rotation when retreating
                break;
            case SharkState.Returning:
                targetDirection = (startPosition - transform.position).normalized;
                currentRotationSpeed = rotationSpeed * 0.7f; // Moderate rotation when returning
                break;
        }
        
        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * currentRotationSpeed);
        }
    }
    
    Vector3 GetRandomPatrolPosition()
    {
        if (useCircularPatrol)
        {
            // Use a more gradual angle change for smoother movement
            float currentAngle = Mathf.Atan2(transform.position.z - startPosition.z, transform.position.x - startPosition.x) * Mathf.Rad2Deg;
            float angleChange = Random.Range(45f, 135f); // More gradual turns
            float newAngle = currentAngle + angleChange;
            
            Vector3 offset = new Vector3(
                Mathf.Cos(newAngle * Mathf.Deg2Rad) * patrolRadius,
                0,
                Mathf.Sin(newAngle * Mathf.Deg2Rad) * patrolRadius
            );
            return startPosition + offset;
        }
        else
        {
            // Add some variation to make movement less predictable
            float xOffset = Random.Range(-patrolRadius, patrolRadius);
            float zOffset = Random.Range(-patrolRadius, patrolRadius);
            
            // Ensure we don't go too far from the center
            Vector3 newPos = startPosition + new Vector3(xOffset, 0, zOffset);
            float distanceFromCenter = Vector3.Distance(newPos, startPosition);
            
            if (distanceFromCenter > patrolRadius)
            {
                newPos = startPosition + (newPos - startPosition).normalized * patrolRadius;
            }
            
            return newPos;
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isAttacking)
        {
            AttackPlayer();
        }
    }
    
    void AttackPlayer()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        
        HealthManager healthManager = HealthManager.Instance;
        if (healthManager != null)
        {
            healthManager.TakeDamage(damageAmount);
            lastAttackTime = Time.time;
            
            Debug.Log($"Shark: Attacked player for {damageAmount} damage!");
            
            // Play bite sound
            if (audioSource != null && sharkBiteSound != null)
            {
                audioSource.PlayOneShot(sharkBiteSound);
            }
            
            // Visual feedback
            StartCoroutine(FlashRed());
            
            // Start retreat behavior
            StartRetreat();
        }
        else
        {
            Debug.LogWarning("Shark: No HealthManager found!");
        }
    }
    
    void StartRetreat()
    {
        if (player == null) return;
        
        // Calculate retreat position (away from player)
        Vector3 directionFromPlayer = (transform.position - player.position).normalized;
        retreatTarget = transform.position + directionFromPlayer * retreatDistance;
        
        // Start retreat state
        currentState = SharkState.Retreating;
        retreatStartTime = Time.time;
        isRetreating = true;
        isAttacking = false;
        
        Debug.Log("Shark: Starting retreat after attack!");
    }
    
    System.Collections.IEnumerator FlashRed()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Color originalColor = renderer.material.color;
            renderer.material.color = Color.red;
            
            yield return new WaitForSeconds(0.2f);
            
            renderer.material.color = originalColor;
        }
    }
    
    // Visual debugging
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Vector3 position = Application.isPlaying ? startPosition : transform.position;
        
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(position, detectionRange);
        
        // Draw attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(position, attackRange);
        
        // Draw patrol area
        Gizmos.color = new Color(sharkColor.r, sharkColor.g, sharkColor.b, 0.3f);
        Gizmos.DrawWireSphere(position, patrolRadius);
        
        // Draw shark direction
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 3f);
        
        // Draw current state
        Gizmos.color = currentState == SharkState.Chasing ? Color.red : Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        
        // Draw retreat target if retreating
        if (currentState == SharkState.Retreating)
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(retreatTarget, 0.5f);
            Gizmos.DrawLine(transform.position, retreatTarget);
        }
    }
    
    // Debug methods
    [ContextMenu("Test Attack")]
    public void TestAttack()
    {
        AttackPlayer();
    }
    
    [ContextMenu("Force Chase")]
    public void ForceChase()
    {
        currentState = SharkState.Chasing;
        Debug.Log("Shark: Forced into chase mode");
    }
    
    [ContextMenu("Return to Patrol")]
    public void ReturnToPatrol()
    {
        currentState = SharkState.Patrolling;
        isAttacking = false;
        isRetreating = false;
        Debug.Log("Shark: Returned to patrol mode");
    }
    
    [ContextMenu("Test Retreat")]
    public void TestRetreat()
    {
        StartRetreat();
    }
}
