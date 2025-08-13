using UnityEngine;
using UnityEngine.UI;

public class Level2UIManager : MonoBehaviour
{
    [Header("UI References")]
    public Canvas mainCanvas;
    public Text coinText;
    public GameObject coinUI;
    public Text healthText;
    public GameObject healthUI;
    public Image healthBarFill;
    public GameObject healthBarUI;
    public Text o2Text;
    public GameObject o2UI;
    public Image o2BarFill;
    public GameObject o2BarUI;
    
    [Header("Coin UI Settings")]
    public string coinFormat = "{0}/10";
    public Color coinTextColor = new Color(1f, 0.8f, 0.2f);
    public Color coinBackgroundColor = new Color(0.2f, 0.1f, 0.05f, 0.95f);
    
    [Header("Health UI Settings")]
    public string healthFormat = "Health: {0}/{1}";
    public Color healthTextColor = Color.white;
    public Color healthBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.95f);
    public Color healthBarColor = Color.green;
    public Color healthBarLowColor = Color.red;
    public float lowHealthThreshold = 25f;
    
    [Header("O2 UI Settings")]
    public string o2Format = "O2: {0:F0}/{1:F0}";
    public Color o2TextColor = new Color(0.2f, 0.6f, 1f, 1f); // Blue
    public Color o2BackgroundColor = new Color(0.1f, 0.2f, 0.3f, 0.95f);
    public Color o2BarColor = new Color(0.2f, 0.6f, 1f, 1f); // Blue
    public Color o2BarLowColor = new Color(1f, 0.5f, 0f, 1f); // Orange
    public Color o2BarCriticalColor = new Color(1f, 0f, 0f, 1f); // Red
    public float lowO2Threshold = 30f;
    public float criticalO2Threshold = 10f;
    
    private static Level2UIManager instance;
    private CoinManager coinManager;
    private HealthManager healthManager;
    private O2Manager o2Manager;
    
    public static Level2UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<Level2UIManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("Level2UIManager");
                    instance = go.AddComponent<Level2UIManager>();
                }
            }
            return instance;
        }
    }
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        StartCoroutine(InitializeUI());
    }
    
    System.Collections.IEnumerator InitializeUI()
    {
        yield return null; // Wait one frame
        
        // Try to find components with retry mechanism
        int retryCount = 0;
        const int maxRetries = 10;
        
        while (retryCount < maxRetries)
        {
            // Find components
            coinManager = FindFirstObjectByType<CoinManager>();
            healthManager = FindFirstObjectByType<HealthManager>();
            o2Manager = FindFirstObjectByType<O2Manager>();
            
            // Check if all critical components are found
            if (healthManager != null && o2Manager != null)
            {
                break;
            }
            
            retryCount++;
            Debug.Log($"Level2UIManager: Retry {retryCount}/{maxRetries} - Waiting for components to initialize...");
            yield return new WaitForSeconds(0.1f);
        }
        
        if (coinManager == null)
        {
            Debug.LogWarning("Level2UIManager: No CoinManager found!");
        }
        
        if (healthManager == null)
        {
            Debug.LogWarning("Level2UIManager: No HealthManager found!");
        }
        
        if (o2Manager == null)
        {
            Debug.LogWarning("Level2UIManager: No O2Manager found!");
        }
        
        // Ensure UI elements are created
        if (healthUI == null)
        {
            CreateHealthUI();
        }
        if (coinUI == null)
        {
            CreateCoinUI();
        }
        if (o2UI == null)
        {
            CreateO2UI();
        }
        
        // Initial UI update
        UpdateCoinUI();
        UpdateHealthUI();
        UpdateO2UI();
        
        Debug.Log("Level2UIManager: Initialization complete");
    }
    
    void Update()
    {
        // Check if UI elements exist, if not recreate them
        if (coinText == null || healthText == null || o2Text == null)
        {
            Debug.Log("Level2UIManager: Missing UI elements detected, recreating...");
            CreateUIElements();
            RefreshComponentReferences();
        }
        
        // Update UI elements if they exist
        if (coinText != null && coinManager != null)
        {
            coinText.text = string.Format(coinFormat, coinManager.currentCoins);
        }
        
        if (healthText != null && healthManager != null)
        {
            float healthPercent = healthManager.HealthPercentage / 100f;
            healthText.text = string.Format(healthFormat, Mathf.RoundToInt(healthManager.CurrentHealth), Mathf.RoundToInt(healthManager.MaxHealth));
            
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = healthPercent;
                healthBarFill.color = healthPercent > lowHealthThreshold / 100f ? healthBarColor : healthBarLowColor;
            }
        }
        
        if (o2Text != null && o2Manager != null)
        {
            float o2Percent = o2Manager.O2Percentage / 100f;
            o2Text.text = string.Format(o2Format, o2Manager.currentO2, o2Manager.maxO2);
            
            if (o2BarFill != null)
            {
                o2BarFill.fillAmount = o2Percent;
                
                // Change color based on O2 level
                if (o2Manager.currentO2 <= criticalO2Threshold)
                {
                    o2BarFill.color = o2BarCriticalColor;
                    o2Text.color = o2BarCriticalColor;
                }
                else if (o2Manager.currentO2 <= lowO2Threshold)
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
    
    void CreateUIElements()
    {
        // Force cleanup any existing UI first
        ForceCleanupExistingUI();
        
        // Ensure canvas exists and persists
        EnsureCanvasExists();
        
        // Create UI elements
        CreateHealthUI();
        CreateCoinUI();
        CreateO2UI();
    }
    
    void ForceCleanupExistingUI()
    {
        if (mainCanvas != null)
        {
            // Find and destroy any existing UI elements
            GameObject[] existingUI = GameObject.FindGameObjectsWithTag("UI");
            foreach (GameObject ui in existingUI)
            {
                if (ui.name.Contains("HealthUI") || ui.name.Contains("CoinUI") || ui.name.Contains("O2UI"))
                {
                    DestroyImmediate(ui);
                }
            }
        }
    }
    
    void EnsureCanvasExists()
    {
        if (mainCanvas == null)
        {
            mainCanvas = FindFirstObjectByType<Canvas>();
            if (mainCanvas == null)
            {
                GameObject canvasGO = new GameObject("MainCanvas");
                mainCanvas = canvasGO.AddComponent<Canvas>();
                mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();
                DontDestroyOnLoad(canvasGO);
            }
        }
    }
    
    void CreateHealthUI()
    {
        if (mainCanvas == null)
        {
            Debug.LogError("Level2UIManager: Cannot create health UI - Canvas is null");
            return;
        }
        
        // Create health UI GameObject
        healthUI = new GameObject("HealthUI");
        healthUI.transform.SetParent(mainCanvas.transform, false);
        healthUI.tag = "UI";
        
        // Set up RectTransform for top-left positioning
        RectTransform rect = healthUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);
        rect.sizeDelta = new Vector2(200, 60);
        
        // Add background
        Image bg = healthUI.AddComponent<Image>();
        bg.color = healthBackgroundColor;
        
        // Create health text
        GameObject textGO = new GameObject("HealthText");
        textGO.transform.SetParent(healthUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.5f);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        healthText = textGO.AddComponent<Text>();
        healthText.text = string.Format(healthFormat, 100, 100);
        healthText.fontSize = 16;
        healthText.color = healthTextColor;
        healthText.alignment = TextAnchor.MiddleLeft;
        
        try
        {
            healthText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("Level2UIManager: Using default font for health text");
        }
        
        // Create health bar
        GameObject barGO = new GameObject("HealthBar");
        barGO.transform.SetParent(healthUI.transform, false);
        
        RectTransform barRect = barGO.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 0);
        barRect.anchorMax = new Vector2(1, 0.5f);
        barRect.offsetMin = new Vector2(10, 5);
        barRect.offsetMax = new Vector2(-10, -5);
        
        // Background for health bar
        Image barBg = barGO.AddComponent<Image>();
        barBg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        
        // Fill for health bar
        GameObject fillGO = new GameObject("HealthBarFill");
        fillGO.transform.SetParent(barGO.transform, false);
        
        RectTransform fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        healthBarFill = fillGO.AddComponent<Image>();
        healthBarFill.color = healthBarColor;
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillAmount = 1f;
        
        Debug.Log("Level2UIManager: Created health UI");
    }
    
    void CreateCoinUI()
    {
        if (mainCanvas == null)
        {
            Debug.LogError("Level2UIManager: Cannot create coin UI - Canvas is null");
            return;
        }
        
        // Create coin UI GameObject
        coinUI = new GameObject("CoinUI");
        coinUI.transform.SetParent(mainCanvas.transform, false);
        coinUI.tag = "UI";
        
        // Set up RectTransform for top-right positioning
        RectTransform rect = coinUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        rect.sizeDelta = new Vector2(150, 40);
        
        // Add background
        Image bg = coinUI.AddComponent<Image>();
        bg.color = coinBackgroundColor;
        
        // Create coin text
        GameObject textGO = new GameObject("CoinText");
        textGO.transform.SetParent(coinUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        coinText = textGO.AddComponent<Text>();
        coinText.text = string.Format(coinFormat, 0);
        coinText.fontSize = 18;
        coinText.color = coinTextColor;
        coinText.alignment = TextAnchor.MiddleCenter;
        
        try
        {
            coinText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("Level2UIManager: Using default font for coin text");
        }
        
        Debug.Log("Level2UIManager: Created coin UI");
    }
    
    void CreateO2UI()
    {
        if (mainCanvas == null)
        {
            Debug.LogError("Level2UIManager: Cannot create O2 UI - Canvas is null");
            return;
        }
        
        // Create O2 UI GameObject
        o2UI = new GameObject("O2UI");
        o2UI.transform.SetParent(mainCanvas.transform, false);
        o2UI.tag = "UI";
        
        // Set up RectTransform for top-left positioning (next to health)
        RectTransform rect = o2UI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(250, -30); // Position next to health UI
        rect.sizeDelta = new Vector2(200, 60);
        
        // Add background
        Image bg = o2UI.AddComponent<Image>();
        bg.color = o2BackgroundColor;
        
        // Create O2 text
        GameObject textGO = new GameObject("O2Text");
        textGO.transform.SetParent(o2UI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.5f);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        o2Text = textGO.AddComponent<Text>();
        o2Text.text = string.Format(o2Format, 100, 100);
        o2Text.fontSize = 16;
        o2Text.color = o2TextColor;
        o2Text.alignment = TextAnchor.MiddleLeft;
        
        try
        {
            o2Text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("Level2UIManager: Using default font for O2 text");
        }
        
        // Create O2 bar
        GameObject barGO = new GameObject("O2Bar");
        barGO.transform.SetParent(o2UI.transform, false);
        
        RectTransform barRect = barGO.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 0);
        barRect.anchorMax = new Vector2(1, 0.5f);
        barRect.offsetMin = new Vector2(10, 5);
        barRect.offsetMax = new Vector2(-10, -5);
        
        // Background for O2 bar
        Image barBg = barGO.AddComponent<Image>();
        barBg.color = new Color(0.05f, 0.1f, 0.15f, 0.8f);
        
        // Fill for O2 bar
        GameObject fillGO = new GameObject("O2BarFill");
        fillGO.transform.SetParent(barGO.transform, false);
        
        RectTransform fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        o2BarFill = fillGO.AddComponent<Image>();
        o2BarFill.color = o2BarColor;
        o2BarFill.type = Image.Type.Filled;
        o2BarFill.fillMethod = Image.FillMethod.Horizontal;
        o2BarFill.fillAmount = 1f;
        
        Debug.Log("Level2UIManager: Created O2 UI");
    }
    
    public void UpdateCoinUI()
    {
        if (coinText != null)
        {
            if (coinManager != null)
            {
                coinText.text = string.Format(coinFormat, coinManager.currentCoins);
                Debug.Log($"Level2UIManager: Updated coin UI to {coinManager.currentCoins}/10");
            }
            else
            {
                coinText.text = string.Format(coinFormat, 0);
                Debug.LogWarning("Level2UIManager: CoinManager not found, using fallback values");
            }
        }
    }
    
    public void UpdateHealthUI()
    {
        if (healthText != null && healthBarFill != null)
        {
            if (healthManager != null)
            {
                healthText.text = string.Format(healthFormat, Mathf.RoundToInt(healthManager.CurrentHealth), Mathf.RoundToInt(healthManager.MaxHealth));
                
                float healthPercentage = healthManager.HealthPercentage / 100f;
                healthBarFill.fillAmount = healthPercentage;
                
                if (healthManager.CurrentHealth <= lowHealthThreshold)
                {
                    healthBarFill.color = healthBarLowColor;
                    healthText.color = healthBarLowColor;
                }
                else
                {
                    healthBarFill.color = healthBarColor;
                    healthText.color = healthTextColor;
                }
                
                if (healthManager.IsDead)
                {
                    healthText.text = "DEAD - Restarting...";
                    healthText.color = Color.red;
                    healthBarFill.fillAmount = 0f;
                }
                
                Debug.Log($"Level2UIManager: Updated health UI to {healthManager.CurrentHealth}/{healthManager.MaxHealth}");
            }
            else
            {
                healthText.text = string.Format(healthFormat, 100, 100);
                healthBarFill.fillAmount = 1f;
                healthBarFill.color = healthBarColor;
                healthText.color = healthTextColor;
                Debug.LogWarning("Level2UIManager: HealthManager not found, using fallback values");
            }
        }
    }
    
    public void UpdateO2UI()
    {
        if (o2Text != null && o2BarFill != null)
        {
            if (o2Manager != null)
            {
                o2Text.text = string.Format(o2Format, o2Manager.currentO2, o2Manager.maxO2);
                
                float o2Percentage = o2Manager.O2Percentage / 100f;
                o2BarFill.fillAmount = o2Percentage;
                
                // Change color based on O2 level
                if (o2Manager.currentO2 <= criticalO2Threshold)
                {
                    o2BarFill.color = o2BarCriticalColor;
                    o2Text.color = o2BarCriticalColor;
                }
                else if (o2Manager.currentO2 <= lowO2Threshold)
                {
                    o2BarFill.color = o2BarLowColor;
                    o2Text.color = o2BarLowColor;
                }
                else
                {
                    o2BarFill.color = o2BarColor;
                    o2Text.color = o2TextColor;
                }
                
                Debug.Log($"Level2UIManager: Updated O2 UI to {o2Manager.currentO2}/{o2Manager.maxO2}");
            }
            else
            {
                o2Text.text = string.Format(o2Format, 100, 100);
                o2BarFill.fillAmount = 1f;
                o2BarFill.color = o2BarColor;
                o2Text.color = o2TextColor;
                Debug.LogWarning("Level2UIManager: O2Manager not found, using fallback values");
            }
        }
    }
    
    void RefreshComponentReferences()
    {
        if (coinManager == null)
        {
            coinManager = FindFirstObjectByType<CoinManager>();
        }
        
        if (healthManager == null)
        {
            healthManager = FindFirstObjectByType<HealthManager>();
        }
        
        if (o2Manager == null)
        {
            o2Manager = FindFirstObjectByType<O2Manager>();
        }
    }
    
    public void RefreshUI()
    {
        UpdateCoinUI();
        UpdateHealthUI();
        UpdateO2UI();
    }
}
