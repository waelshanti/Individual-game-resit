using UnityEngine;
using UnityEngine.UI;

public class O2Manager : MonoBehaviour
{
    [Header("O2 Settings")]
    public float maxO2 = 100f;
    public float currentO2 = 100f;
    public float o2DrainRate = 2f; // O2 lost per second
    
    [Header("UI Elements")]
    public Text o2Text;
    public Image o2BarFill;
    public GameObject o2UI;
    
    [Header("UI Settings")]
    public string o2Format = "O2: {0:F0}/{1:F0}";
    public Color o2TextColor = new Color(0.2f, 0.6f, 1f, 1f); // Blue
    public Color o2BackgroundColor = new Color(0.1f, 0.2f, 0.3f, 0.95f);
    public Color o2BarColor = new Color(0.2f, 0.6f, 1f, 1f); // Blue
    public Color o2BarLowColor = new Color(1f, 0.5f, 0f, 1f); // Orange
    public Color o2BarCriticalColor = new Color(1f, 0f, 0f, 1f); // Red
    public float lowO2Threshold = 30f;
    public float criticalO2Threshold = 10f;
    
    private bool isO2Draining = true;
    private UIManager uiManager;
    
    void Start()
    {
        currentO2 = maxO2;
        
        // Try to find Level2UIManager first (for Level 2)
        Level2UIManager level2UI = Level2UIManager.Instance;
        if (level2UI != null)
        {
            uiManager = null; // We don't need the original UIManager in Level 2
        }
        else
        {
            // Fallback to original UIManager (for Level 1)
            uiManager = UIManager.Instance;
        }
        
        UpdateUI();
    }
    
    void Update()
    {
        if (isO2Draining && currentO2 > 0)
        {
            currentO2 -= o2DrainRate * Time.deltaTime;
            currentO2 = Mathf.Max(0, currentO2);
            UpdateUI();
            
            // Check for O2 depletion
            if (currentO2 <= 0)
            {
                OnO2Depleted();
            }
        }
    }
    
    public void UpdateUI()
    {
        // Try to find Level2UIManager first (for Level 2)
        Level2UIManager level2UI = Level2UIManager.Instance;
        if (level2UI != null)
        {
            level2UI.UpdateO2UI();
        }
        else
        {
            // Fallback to original UIManager (for Level 1)
            if (uiManager != null)
            {
                // Original UIManager doesn't have UpdateO2UI, so we'll just log
                Debug.Log($"O2Manager: Current O2: {currentO2}/{maxO2}");
            }
            else
            {
                // Fallback UI update
                if (o2Text != null)
                {
                    o2Text.text = string.Format(o2Format, currentO2, maxO2);
                }
                
                if (o2BarFill != null)
                {
                    float o2Percentage = currentO2 / maxO2;
                    o2BarFill.fillAmount = o2Percentage;
                    
                    // Change color based on O2 level
                    if (currentO2 <= criticalO2Threshold)
                    {
                        o2BarFill.color = o2BarCriticalColor;
                        o2Text.color = o2BarCriticalColor;
                    }
                    else if (currentO2 <= lowO2Threshold)
                    {
                        o2BarFill.color = o2BarLowColor;
                        o2Text.color = o2BarLowColor;
                    }
                    else
                    {
                        o2BarFill.color = o2BarColor;
                        o2Text.color = o2TextColor;
                    }
                }
            }
        }
    }
    
    public void AddO2(float amount)
    {
        currentO2 += amount;
        currentO2 = Mathf.Min(currentO2, maxO2);
        UpdateUI();
    }
    
    public void SetO2DrainRate(float rate)
    {
        o2DrainRate = rate;
    }
    
    public void StopO2Drain()
    {
        isO2Draining = false;
    }
    
    public void StartO2Drain()
    {
        isO2Draining = true;
    }
    
    private void OnO2Depleted()
    {
        Debug.Log("O2 Depleted! Player dies instantly.");
        // Kill the player instantly when O2 reaches 0
        HealthManager healthManager = FindFirstObjectByType<HealthManager>();
        if (healthManager != null)
        {
            healthManager.TakeDamage(healthManager.CurrentHealth); // Kill instantly
        }
    }
    
    void OnEnable()
    {
        // Listen for player respawn events
        HealthManager.OnPlayerRespawn += ResetO2OnRespawn;
    }
    
    void OnDisable()
    {
        // Stop listening for player respawn events
        HealthManager.OnPlayerRespawn -= ResetO2OnRespawn;
    }
    
    private void ResetO2OnRespawn()
    {
        // Reset O2 to full when player respawns
        currentO2 = maxO2;
        UpdateUI();
        Debug.Log("O2 reset to full on player respawn");
    }
    
    public float O2Percentage
    {
        get { return (currentO2 / maxO2) * 100f; }
    }
    
    public bool IsO2Depleted
    {
        get { return currentO2 <= 0; }
    }
}
