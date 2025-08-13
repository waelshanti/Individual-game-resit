using UnityEngine;

public class OxygenPickup : MonoBehaviour
{
    [Header("Oxygen Pickup Settings")]
    public int oxygenAmount = 25;
    public bool destroyOnPickup = true;
    public bool canOxygenAboveMax = false;
    
    [Header("Visual Settings")]
    public bool rotateInPlace = true;
    public float rotationSpeed = 90f;
    public bool bobUpAndDown = true;
    public float bobSpeed = 2f;
    public float bobHeight = 0.5f;
    
    private Vector3 startPosition;
    private float bobTimer = 0f;
    
    void Start()
    {
        startPosition = transform.position;
    }
    
    void Update()
    {
        // Rotate the pickup
        if (rotateInPlace)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
        
        // Bob up and down
        if (bobUpAndDown)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            float newY = startPosition.y + Mathf.Sin(bobTimer) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OxygenManager oxygenManager = other.GetComponent<OxygenManager>();
            if (oxygenManager != null)
            {
                oxygenManager.AddOxygen(oxygenAmount);
                
                if (showDebugInfo)
                {
                    Debug.Log($"OxygenPickup: Player collected {oxygenAmount} oxygen");
                }
                
                if (destroyOnPickup)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
    
    private bool showDebugInfo = true;
}
