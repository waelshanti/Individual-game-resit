using UnityEngine;

public class OxygenBubble : MonoBehaviour
{
    [Header("Oxygen Bubble Settings")]
    public float oxygenRestoreAmount = 10f;
    public float rotationSpeed = 45f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.3f;
    
    [Header("Visual Effects")]
    public Color bubbleColor = new Color(0.2f, 0.6f, 1f, 0.8f); // Blue with transparency
    public bool useParticleEffect = true;
    public GameObject collectEffect;
    
    private Vector3 startPosition;
    private float bobTimer = 0f;
    private O2Manager o2Manager;
    
    void Start()
    {
        startPosition = transform.position;
        o2Manager = FindFirstObjectByType<O2Manager>();
        
        // Set bubble color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = bubbleColor;
        }
    }
    
    void Update()
    {
        // Rotate the bubble
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        bobTimer += Time.deltaTime * bobSpeed;
        float bobOffset = Mathf.Sin(bobTimer) * bobHeight;
        transform.position = startPosition + Vector3.up * bobOffset;
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"OxygenBubble {gameObject.name} triggered by: {other.name} (Tag: {other.tag})");
        if (other.CompareTag("Player"))
        {
            Debug.Log($"OxygenBubble {gameObject.name} collected by player!");
            CollectBubble();
        }
    }
    
    void CollectBubble()
    {
        // Play collection effect
        if (useParticleEffect && collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        // Find O2Manager dynamically (in case it was created after this bubble)
        if (o2Manager == null)
        {
            o2Manager = FindFirstObjectByType<O2Manager>();
            Debug.Log($"OxygenBubble {gameObject.name} found O2Manager: {o2Manager != null}");
        }
        
        // Add oxygen to manager
        if (o2Manager != null)
        {
            o2Manager.AddO2(oxygenRestoreAmount);
            Debug.Log($"OxygenBubble {gameObject.name} restored {oxygenRestoreAmount} O2. New O2: {o2Manager.currentO2}/{o2Manager.maxO2}");
        }
        else
        {
            Debug.LogError($"OxygenBubble {gameObject.name} could not find O2Manager!");
        }
        
        // Play sound effect (if you have audio)
        // AudioSource.PlayClipAtPoint(bubbleSound, transform.position);
        
        // Destroy the bubble
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
