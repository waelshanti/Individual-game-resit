using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damageAmount = 25f;
    public bool damageOnEnter = true;
    public bool damageOnStay = false;
    public float damageInterval = 1f; // Time between damage ticks when damageOnStay is true
    
    [Header("Visual Feedback")]
    public Color triggerColor = Color.red;
    public bool showGizmos = true;
    
    private float lastDamageTime = 0f;
    
    void Start()
    {
        // Set the trigger color for visual feedback
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = triggerColor;
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (damageOnEnter && other.CompareTag("Player"))
        {
            DamagePlayer();
        }
    }
    
    void OnTriggerStay(Collider other)
    {
        if (damageOnStay && other.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime >= damageInterval)
            {
                DamagePlayer();
                lastDamageTime = Time.time;
            }
        }
    }
    
    void DamagePlayer()
    {
        HealthManager healthManager = HealthManager.Instance;
        if (healthManager != null)
        {
            healthManager.TakeDamage(damageAmount);
            Debug.Log($"DamageTrigger: Dealt {damageAmount} damage to player");
        }
        else
        {
            Debug.LogWarning("DamageTrigger: No HealthManager found!");
        }
    }
    
    // Visual debugging
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        Gizmos.color = triggerColor;
        
        // Draw the trigger area
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            if (col is BoxCollider boxCollider)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
            }
            else if (col is SphereCollider sphereCollider)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius);
            }
            else if (col is CapsuleCollider capsuleCollider)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(capsuleCollider.center, new Vector3(capsuleCollider.radius * 2, capsuleCollider.height, capsuleCollider.radius * 2));
            }
        }
    }
    
    // Debug methods
    [ContextMenu("Test Damage")]
    public void TestDamage()
    {
        DamagePlayer();
    }
    
    [ContextMenu("Toggle Damage On Stay")]
    public void ToggleDamageOnStay()
    {
        damageOnStay = !damageOnStay;
        Debug.Log($"DamageTrigger: Damage on stay = {damageOnStay}");
    }
}
