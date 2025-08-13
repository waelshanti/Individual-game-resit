using UnityEngine;
using System.Collections;

public class Platform : MonoBehaviour
{
    [Header("Platform Properties")]
    public bool isBreakable = false;
    public bool isMoving = false;
    public bool isBouncy = false;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;
    public float moveDistance = 3f;
    
    [Header("Breakable Platform Settings")]
    public float disappearDelay = 1f;
    public float reappearDelay = 4f;
    public bool isCurrentlyBroken = false;
    
    [Header("Bouncy Platform Settings")]
    public float bounceForce = 15f;
    public float bounceMultiplier = 2.5f;
    public bool useMultiplier = true;
    public Color bouncyColor = new Color(1f, 0.8f, 0.2f, 1f); // Yellow/orange
    public bool useSpringAnimation = true;
    public float springCompression = 0.3f;
    public float springSpeed = 8f;
    
    [Header("Random Movement Settings")]
    public bool useRandomMovement = true;
    public float minSpeed = 1f;
    public float maxSpeed = 4f;
    public float minDistance = 2f;
    public float maxDistance = 5f;
    
    private Vector3 startPosition;
    private float moveTimer = 0f;
    private Vector3 originalScale;
    private Vector3 originalPosition;
    private bool isCompressed = false;
    private float compressionTimer = 0f;
    private BouncyPlatform bouncyComponent;
    
    void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale;
        originalPosition = transform.position;
        
        Debug.Log($"Platform {gameObject.name} Start() - isBreakable: {isBreakable}, isMoving: {isMoving}, isBouncy: {isBouncy}");
        
        // Randomize movement properties if enabled
        if (useRandomMovement && isMoving)
        {
            RandomizeMovement();
        }
        
        // Setup bouncy platform
        if (isBouncy)
        {
            SetupBouncyPlatform();
        }
        
        // Add a trigger collider on top for better player detection
        if (isBreakable)
        {
            Debug.Log($"Adding trigger collider to breakable platform: {gameObject.name}");
            AddTriggerCollider();
        }
        else
        {
            Debug.Log($"Platform {gameObject.name} is not breakable, skipping trigger collider");
        }
    }
    
    void SetupBouncyPlatform()
    {
        Debug.Log($"Setting up bouncy platform: {gameObject.name}");
        
        // Set bouncy color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = bouncyColor;
        }
        
        // Check if we already have a BouncyPlatform component
        bouncyComponent = GetComponent<BouncyPlatform>();
        if (bouncyComponent == null)
        {
            // Add BouncyPlatform component for additional functionality
            bouncyComponent = gameObject.AddComponent<BouncyPlatform>();
        }
        
        // Configure the bouncy component with our settings
        if (bouncyComponent != null)
        {
            bouncyComponent.bounceForce = bounceForce;
            bouncyComponent.bounceMultiplier = bounceMultiplier;
            bouncyComponent.useMultiplier = useMultiplier;
            bouncyComponent.bouncyColor = bouncyColor;
            bouncyComponent.useSpringAnimation = useSpringAnimation;
            bouncyComponent.springCompression = springCompression;
            bouncyComponent.springSpeed = springSpeed;
        }
        
        Debug.Log($"Bouncy platform setup complete for {gameObject.name}");
    }
    
    void AddTriggerCollider()
    {
        Debug.Log($"Creating trigger collider for {gameObject.name}");
        
        // Create a trigger collider slightly above the platform
        GameObject triggerObject = new GameObject($"{gameObject.name}_Trigger");
        triggerObject.transform.SetParent(transform);
        triggerObject.transform.localPosition = Vector3.up * 0.1f; // Slightly above the platform
        
        // Add a box collider as trigger
        BoxCollider triggerCollider = triggerObject.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(2.5f, 0.2f, 2.5f); // Slightly smaller than platform
        
        // Add this script to the trigger object
        PlatformTrigger triggerScript = triggerObject.AddComponent<PlatformTrigger>();
        triggerScript.parentPlatform = this;
        
        Debug.Log($"Successfully added trigger collider '{triggerObject.name}' to {gameObject.name} at position {triggerObject.transform.position}");
    }
    
    void Update()
    {
        if (isMoving)
        {
            moveTimer += Time.deltaTime * moveSpeed;
            float offset = Mathf.Sin(moveTimer) * moveDistance;
            transform.position = startPosition + (moveDirection.normalized * offset);
        }
        
        // Handle bouncy platform spring animation
        if (isBouncy && useSpringAnimation && isCompressed)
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
        Debug.Log($"Collision detected on {gameObject.name} with {collision.gameObject.name} (Tag: {collision.gameObject.tag})");
        CheckForPlayer(collision.gameObject);
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger detected on {gameObject.name} with {other.gameObject.name} (Tag: {other.gameObject.tag})");
        CheckForPlayer(other.gameObject);
    }
    
    void CheckForPlayer(GameObject obj)
    {
        // Check if it's the player by tag or PlayerController component
        bool isPlayer = obj.CompareTag("Player") || obj.GetComponent<PlayerController>() != null;
        
        if (isPlayer)
        {
            // Handle player landing on platform
            Debug.Log($"Player landed on {gameObject.name} - isBreakable: {isBreakable}, isCurrentlyBroken: {isCurrentlyBroken}, isBouncy: {isBouncy}");
            
            if (isBouncy)
            {
                Debug.Log($"Bouncing player on {gameObject.name}");
                BouncePlayer(obj);
            }
            else if (isBreakable && !isCurrentlyBroken)
            {
                Debug.Log($"Starting disappear sequence for {gameObject.name}");
                // Start disappearing sequence
                StartCoroutine(DisappearAndReappear());
            }
            else if (isBreakable && isCurrentlyBroken)
            {
                Debug.Log($"Platform {gameObject.name} is already broken, ignoring collision");
            }
            else if (!isBreakable)
            {
                Debug.Log($"Platform {gameObject.name} is not breakable");
            }
        }
    }
    
    public System.Collections.IEnumerator DisappearAndReappear()
    {
        isCurrentlyBroken = true;
        
        // Wait before disappearing
        yield return new WaitForSeconds(disappearDelay);
        
        // Visual feedback - make platform shake before disappearing
        Vector3 originalPosition = transform.position;
        float shakeTime = 0f;
        float shakeDuration = 0.5f;
        
        while (shakeTime < shakeDuration)
        {
            shakeTime += Time.deltaTime;
            transform.position = originalPosition + Random.insideUnitSphere * 0.1f;
            yield return null;
        }
        
        // Disappear the platform
        Renderer renderer = GetComponent<Renderer>();
        Collider collider = GetComponent<Collider>();
        
        if (renderer != null)
        {
            renderer.enabled = false;
        }
        if (collider != null)
        {
            collider.enabled = false;
        }
        
        Debug.Log($"Platform {gameObject.name} disappeared");
        
        // Wait before reappearing
        yield return new WaitForSeconds(reappearDelay);
        
        // Reappear the platform
        if (renderer != null)
        {
            renderer.enabled = true;
        }
        if (collider != null)
        {
            collider.enabled = true;
        }
        
        // Reset position
        transform.position = originalPosition;
        
        isCurrentlyBroken = false;
        Debug.Log($"Platform {gameObject.name} reappeared");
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
            
            Debug.Log($"Platform {gameObject.name} applied {finalBounceForce} bounce force to player");
        }
        
        // Start spring animation
        if (useSpringAnimation)
        {
            isCompressed = true;
            compressionTimer = 0f;
        }
    }
    
    void RandomizeMovement()
    {
        // Randomize speed
        moveSpeed = Random.Range(minSpeed, maxSpeed);
        
        // Randomize distance
        moveDistance = Random.Range(minDistance, maxDistance);
        
        // Randomize direction (8 possible directions)
        int directionChoice = Random.Range(0, 8);
        switch (directionChoice)
        {
            case 0: moveDirection = Vector3.right; break;      // Right
            case 1: moveDirection = Vector3.left; break;       // Left
            case 2: moveDirection = Vector3.forward; break;    // Forward
            case 3: moveDirection = Vector3.back; break;       // Back
            case 4: moveDirection = Vector3.up; break;         // Up
            case 5: moveDirection = Vector3.down; break;       // Down
            case 6: moveDirection = (Vector3.right + Vector3.forward).normalized; break; // Diagonal forward-right
            case 7: moveDirection = (Vector3.right + Vector3.back).normalized; break;    // Diagonal back-right
        }
        
        Debug.Log($"Platform {gameObject.name} randomized: Speed={moveSpeed:F1}, Distance={moveDistance:F1}, Direction={moveDirection}");
    }
    
    [ContextMenu("Toggle Bouncy")]
    public void ToggleBouncy()
    {
        isBouncy = !isBouncy;
        
        if (isBouncy)
        {
            SetupBouncyPlatform();
            Debug.Log($"Platform {gameObject.name} is now bouncy");
        }
        else
        {
            // Remove bouncy component if it exists
            if (bouncyComponent != null)
            {
                DestroyImmediate(bouncyComponent);
                bouncyComponent = null;
            }
            
            // Reset color to default
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.gray; // Default platform color
            }
            
            Debug.Log($"Platform {gameObject.name} is no longer bouncy");
        }
    }
    
    [ContextMenu("Make Bouncy")]
    public void MakeBouncy()
    {
        if (!isBouncy)
        {
            ToggleBouncy();
        }
    }
    
    [ContextMenu("Remove Bouncy")]
    public void RemoveBouncy()
    {
        if (isBouncy)
        {
            ToggleBouncy();
        }
    }
}
