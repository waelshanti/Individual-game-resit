using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    public int coinValue = 1;
    public float rotationSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.5f;
    
    [Header("Visual Effects")]
    public Color coinColor = Color.yellow;
    public bool useParticleEffect = true;
    public GameObject collectEffect;
    
    private Vector3 startPosition;
    private float bobTimer = 0f;
    private CoinManager coinManager;
    
    void Start()
    {
        startPosition = transform.position;
        coinManager = FindFirstObjectByType<CoinManager>();
        
        // Set coin color
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial.color = coinColor;
        }
    }
    
    void Update()
    {
        // Rotate the coin
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        bobTimer += Time.deltaTime * bobSpeed;
        float bobOffset = Mathf.Sin(bobTimer) * bobHeight;
        transform.position = startPosition + Vector3.up * bobOffset;
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Coin {gameObject.name} triggered by: {other.name} (Tag: {other.tag})");
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Coin {gameObject.name} collected by player!");
            CollectCoin();
        }
    }
    
    void CollectCoin()
    {
        // Play collection effect
        if (useParticleEffect && collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }
        
        // Find CoinManager dynamically (in case it was created after this coin)
        if (coinManager == null)
        {
            coinManager = FindFirstObjectByType<CoinManager>();
            Debug.Log($"Coin {gameObject.name} found CoinManager: {coinManager != null}");
        }
        
        // Add coin to manager
        if (coinManager != null)
        {
            coinManager.AddCoin(coinValue);
            Debug.Log($"Coin {gameObject.name} added to manager. New count: {coinManager.currentCoins}/{coinManager.totalCoins}");
        }
        else
        {
            Debug.LogError($"Coin {gameObject.name} could not find CoinManager!");
        }
        
        // Play sound effect
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.PlaySFX("CoinCollect");
        }
        
        // Destroy the coin
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
