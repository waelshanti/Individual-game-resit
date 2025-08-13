using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public Canvas mainCanvas;
    public Text coinText;
    public GameObject coinUI;
    public Text doorPromptText;
    public Image doorPromptBackground;
    public GameObject doorPromptUI;
    public Text healthText;
    public GameObject healthUI;
    public Image healthBarFill;
    public GameObject healthBarUI;
    
    [Header("Coin UI Settings")]
    public string coinFormat = "{0}/10";
    public Color coinTextColor = new Color(1f, 0.8f, 0.2f);
    public Color coinBackgroundColor = new Color(0.2f, 0.1f, 0.05f, 0.95f);
    
    [Header("Door Prompt Settings")]
    public string lockedMessage = "Door Locked\nCollect 10 coins to unlock";
    public string unlockedMessage = "Press E to Enter\nComplete Level";
    public KeyCode interactKey = KeyCode.E;
    public Color lockedTextColor = Color.red;
    public Color unlockedTextColor = Color.green;
    public Color lockedBackgroundColor = new Color(0.2f, 0.1f, 0.1f, 0.8f);
    public Color unlockedBackgroundColor = new Color(0.1f, 0.2f, 0.1f, 0.8f);
    
    [Header("Health UI Settings")]
    public string healthFormat = "Health: {0}/{1}";
    public Color healthTextColor = Color.white;
    public Color healthBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.95f);
    public Color healthBarColor = Color.green;
    public Color healthBarLowColor = Color.red;
    public float lowHealthThreshold = 25f;
    
    [Header("Checkpoint UI Settings")]
    public string checkpointMessageFormat = "{0}";
    public Color checkpointTextColor = Color.cyan;
    public Color checkpointBackgroundColor = new Color(0.1f, 0.3f, 0.3f, 0.9f);
    public GameObject checkpointMessageUI;
    public Text checkpointMessageText;
    public Image checkpointMessageBackground;
    
    private static UIManager instance;
    private CoinManager coinManager;
    private LevelDoor levelDoor;
    private HealthManager healthManager;
    private bool doorPromptVisible = false;
    
    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<UIManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("UIManager");
                    instance = go.AddComponent<UIManager>();
                }
            }
            return instance;
        }
    }
    
    void Awake()
    {
        // Check if we're in Level 2 scene - if so, destroy this UIManager
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Level2")
        {
            Debug.Log("UIManager: Level 2 detected, destroying Level 1 UIManager to prevent conflicts");
            Destroy(gameObject);
            return;
        }
        
        // Singleton pattern - only for Level 1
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
        
        // Listen for scene changes
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        
        InitializeUI();
    }
    
    void Start()
    {
        // Wait a frame to ensure all components are initialized
        StartCoroutine(InitializeAfterFrame());
    }
    
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // If we're loading Level 2, destroy this UIManager to prevent conflicts
        if (scene.name == "Level2")
        {
            Debug.Log("UIManager: Level 2 scene loaded, destroying Level 1 UIManager");
            
            // Clean up any existing UI elements
            if (mainCanvas != null)
            {
                // Find and destroy any UI elements created by this UIManager
                Text[] allTexts = mainCanvas.GetComponentsInChildren<Text>();
                foreach (Text text in allTexts)
                {
                    if (text.text.Contains("/10") || text.text.Contains("Health:"))
                    {
                        Debug.Log($"UIManager: Destroying Level 1 UI element: {text.name}");
                        DestroyImmediate(text.gameObject);
                    }
                }
                
                Image[] allImages = mainCanvas.GetComponentsInChildren<Image>();
                foreach (Image image in allImages)
                {
                    if (image.name.Contains("CoinCounterUI") || image.name.Contains("HealthUI"))
                    {
                        Debug.Log($"UIManager: Destroying Level 1 UI element: {image.name}");
                        DestroyImmediate(image.gameObject);
                    }
                }
            }
            
            // Ensure Level2UIManager exists
            Level2UIManager level2UI = FindFirstObjectByType<Level2UIManager>();
            if (level2UI == null)
            {
                GameObject level2UIGO = new GameObject("Level2UIManager");
                level2UIGO.AddComponent<Level2UIManager>();
                Debug.Log("UIManager: Created Level2UIManager for Level 2");
            }
            
            // Destroy this UIManager
            Destroy(gameObject);
            return;
        }
        
        // Reinitialize UI when a new scene is loaded (only for Level 1)
        Debug.Log("UIManager: Scene loaded, reinitializing UI");
        
        // Reset component references
        coinManager = null;
        levelDoor = null;
        healthManager = null;
        
        // Clear UI references but don't destroy the canvas
        healthUI = null;
        coinUI = null;
        doorPromptUI = null;
        healthText = null;
        coinText = null;
        doorPromptText = null;
        healthBarFill = null;
        
        // Force recreate UI elements after a short delay
        Invoke("ForceRecreateUIAfterSceneLoad", 0.1f);
    }
    
    void ForceRecreateUIAfterSceneLoad()
    {
        Debug.Log("UIManager: Force recreating UI after scene load...");
        
        // Ensure canvas exists
        EnsureCanvasExists();
        
        // Force recreate all UI elements
        CreateUIElements();
        
        // Update UI immediately
        RefreshComponentReferences();
        RefreshUI();
        
        Debug.Log("UIManager: UI recreation after scene load complete!");
    }
    
    void OnDestroy()
    {
        // Unsubscribe from scene events
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void EnsureCanvasExists()
    {
        if (mainCanvas == null)
        {
            // Try to find existing canvas first
            mainCanvas = FindFirstObjectByType<Canvas>();
            
            if (mainCanvas == null)
            {
                // Create new canvas
                GameObject canvasGO = new GameObject("MainCanvas");
                mainCanvas = canvasGO.AddComponent<Canvas>();
                mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                mainCanvas.sortingOrder = 100;
                
                CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                
                canvasGO.AddComponent<GraphicRaycaster>();
                
                // Make the canvas persist
                DontDestroyOnLoad(canvasGO);
                
                Debug.Log("UIManager: Recreated main Canvas");
            }
            else
            {
                // Ensure existing canvas persists
                DontDestroyOnLoad(mainCanvas.gameObject);
                Debug.Log("UIManager: Found existing Canvas and made it persistent");
            }
        }
    }
    
    System.Collections.IEnumerator InitializeAfterFrame()
    {
        yield return null; // Wait one frame
        
        // Try to find components with retry mechanism
        int retryCount = 0;
        const int maxRetries = 10;
        
        while (retryCount < maxRetries)
        {
            // Find components
            coinManager = FindFirstObjectByType<CoinManager>();
            levelDoor = FindFirstObjectByType<LevelDoor>();
            healthManager = FindFirstObjectByType<HealthManager>();
            
            // Check if all critical components are found
            if (healthManager != null) // HealthManager is most critical for UI
            {
                break;
            }
            
            retryCount++;
            Debug.Log($"UIManager: Retry {retryCount}/{maxRetries} - Waiting for components to initialize...");
            yield return new WaitForSeconds(0.1f); // Wait 0.1 seconds between retries
        }
        
        if (coinManager == null)
        {
            Debug.LogWarning("UIManager: No CoinManager found!");
        }
        else
        {
            Debug.Log("UIManager: Found CoinManager");
        }
        
        if (levelDoor == null)
        {
            Debug.LogWarning("UIManager: No LevelDoor found!");
        }
        else
        {
            Debug.Log("UIManager: Found LevelDoor");
        }
        
        if (healthManager == null)
        {
            Debug.LogWarning("UIManager: No HealthManager found!");
        }
        else
        {
            Debug.Log("UIManager: Found HealthManager");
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
        if (doorPromptUI == null)
        {
            CreateDoorPromptUI();
        }
        
        // Initial UI update
        UpdateCoinUI();
        UpdateHealthUI();
        SetDoorPromptVisible(false);
        
        Debug.Log("UIManager: Initialization complete");
    }
    
    void Update()
    {
        // Check if UI elements exist, if not recreate them
        if (coinText == null || healthText == null || doorPromptUI == null)
        {
            Debug.Log("UIManager: Missing UI elements detected, recreating...");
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
        
        // Check for door prompt
        if (levelDoor != null && doorPromptUI != null)
        {
            bool shouldShowPrompt = levelDoor.IsPlayerInRange();
            if (shouldShowPrompt != doorPromptVisible)
            {
                doorPromptVisible = shouldShowPrompt;
                doorPromptUI.SetActive(doorPromptVisible);
                
                if (doorPromptVisible)
                {
                    if (levelDoor.CanInteract())
                    {
                        doorPromptText.text = unlockedMessage;
                        doorPromptText.color = unlockedTextColor;
                        doorPromptBackground.color = unlockedBackgroundColor;
                    }
                    else
                    {
                        doorPromptText.text = lockedMessage;
                        doorPromptText.color = lockedTextColor;
                        doorPromptBackground.color = lockedBackgroundColor;
                    }
                }
            }
        }
    }
    
    void InitializeUI()
    {
        // Force cleanup any existing UI first
        ForceCleanupExistingUI();
        
        // Ensure canvas exists and persists
        EnsureCanvasExists();
        
        // Create coin UI if it doesn't exist
        if (coinUI == null)
        {
            CreateCoinUI();
        }
        
        // Create door prompt UI if it doesn't exist
        if (doorPromptUI == null)
        {
            CreateDoorPromptUI();
        }
        
        // Create health UI if it doesn't exist
        if (healthUI == null)
        {
            CreateHealthUI();
        }
        
        // Create checkpoint message UI if it doesn't exist
        if (checkpointMessageUI == null)
        {
            CreateCheckpointMessageUI();
        }
    }
    
    void ForceCleanupExistingUI()
    {
        Debug.Log("UIManager: Force cleaning existing UI");
        
        // Find and destroy ANY coin UI that's in the wrong position or duplicated
        Text[] allTexts = FindObjectsByType<Text>(FindObjectsSortMode.None);
        foreach (Text text in allTexts)
        {
            if (text.text.Contains("/10"))
            {
                // Check if this text is positioned in the center of the screen (wrong position)
                RectTransform rect = text.GetComponent<RectTransform>();
                if (rect != null)
                {
                    // If the text is near the center of the screen (wrong position), destroy it
                    Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
                    Vector2 textPosition = rect.position;
                    float distanceFromCenter = Vector2.Distance(textPosition, screenCenter);
                    
                    if (distanceFromCenter < 200f) // If within 200 pixels of center
                    {
                        Debug.Log($"UIManager: Destroying misplaced coin text at center: {text.name} at position {textPosition}");
                        DestroyImmediate(text.gameObject);
                        continue;
                    }
                }
                
                // Also destroy if it's not our UI
                if (!IsOurUI(text.transform))
                {
                    Debug.Log($"UIManager: Destroying non-our coin text: {text.name}");
                    DestroyImmediate(text.gameObject);
                }
            }
        }
        
        // Find and destroy any existing UI backgrounds that are not ours
        Image[] allImages = FindObjectsByType<Image>(FindObjectsSortMode.None);
        foreach (Image image in allImages)
        {
            if (image.GetComponent<RectTransform>() != null && !IsOurUI(image.transform))
            {
                Debug.Log($"UIManager: Destroying existing UI image: {image.name}");
                DestroyImmediate(image.gameObject);
            }
        }
    }
    
    bool IsOurUI(Transform obj)
    {
        Transform current = obj;
        while (current != null)
        {
            if (current.name.Contains("UIManager") || 
                current.name.Contains("CoinCounterUI") || 
                current.name.Contains("DoorPromptUI") ||
                current.name.Contains("MainCanvas"))
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }
    
    void CreateCoinUI()
    {
        // Ensure canvas exists
        if (mainCanvas == null)
        {
            Debug.LogError("UIManager: Cannot create coin UI - Canvas is null");
            return;
        }
        
        // Create coin UI GameObject
        coinUI = new GameObject("CoinCounterUI");
        coinUI.transform.SetParent(mainCanvas.transform, false);
        
        // Set up RectTransform for top-right positioning
        RectTransform rect = coinUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        rect.sizeDelta = new Vector2(160, 50);
        
        // Add background
        Image bg = coinUI.AddComponent<Image>();
        bg.color = coinBackgroundColor;
        
        // Create text
        GameObject textGO = new GameObject("CoinText");
        textGO.transform.SetParent(coinUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        coinText = textGO.AddComponent<Text>();
        coinText.text = string.Format(coinFormat, 0);
        coinText.fontSize = 20;
        coinText.color = coinTextColor;
        coinText.alignment = TextAnchor.MiddleCenter;
        coinText.fontStyle = FontStyle.Bold;
        
        try
        {
            coinText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("UIManager: Using default font for coin text");
        }
        
        Debug.Log("UIManager: Created coin UI");
    }
    
    void CreateDoorPromptUI()
    {
        // Ensure canvas exists
        if (mainCanvas == null)
        {
            Debug.LogError("UIManager: Cannot create door prompt UI - Canvas is null");
            return;
        }
        
        // Create door prompt UI GameObject
        doorPromptUI = new GameObject("DoorPromptUI");
        doorPromptUI.transform.SetParent(mainCanvas.transform, false);
        
        // Set up RectTransform for center positioning
        RectTransform rect = doorPromptUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(300, 100);
        rect.anchoredPosition = new Vector2(0, 200);
        
        // Add background
        doorPromptBackground = doorPromptUI.AddComponent<Image>();
        doorPromptBackground.color = lockedBackgroundColor;
        
        // Create text
        GameObject textGO = new GameObject("DoorPromptText");
        textGO.transform.SetParent(doorPromptUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        doorPromptText = textGO.AddComponent<Text>();
        doorPromptText.text = lockedMessage;
        doorPromptText.fontSize = 18;
        doorPromptText.color = lockedTextColor;
        doorPromptText.alignment = TextAnchor.MiddleCenter;
        
        try
        {
            doorPromptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("UIManager: Using default font for door prompt text");
        }
        
        // Hide initially
        doorPromptUI.SetActive(false);
        
        Debug.Log("UIManager: Created door prompt UI");
    }
    
    void CreateHealthUI()
    {
        // Ensure canvas exists
        if (mainCanvas == null)
        {
            Debug.LogError("UIManager: Cannot create health UI - Canvas is null");
            return;
        }
        
        // Create health UI GameObject
        healthUI = new GameObject("HealthUI");
        healthUI.transform.SetParent(mainCanvas.transform, false);
        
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
        healthText.fontStyle = FontStyle.Bold;
        
        try
        {
            healthText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("UIManager: Using default font for health text");
        }
        
        // Create health bar background
        GameObject healthBarBGO = new GameObject("HealthBarBackground");
        healthBarBGO.transform.SetParent(healthUI.transform, false);
        
        RectTransform healthBarBGRect = healthBarBGO.AddComponent<RectTransform>();
        healthBarBGRect.anchorMin = new Vector2(0, 0);
        healthBarBGRect.anchorMax = new Vector2(1, 0.5f);
        healthBarBGRect.offsetMin = new Vector2(10, 5);
        healthBarBGRect.offsetMax = new Vector2(-10, -5);
        
        Image healthBarBG = healthBarBGO.AddComponent<Image>();
        healthBarBG.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        
        // Create health bar fill
        GameObject healthBarFillGO = new GameObject("HealthBarFill");
        healthBarFillGO.transform.SetParent(healthBarBGO.transform, false);
        
        RectTransform healthBarFillRect = healthBarFillGO.AddComponent<RectTransform>();
        healthBarFillRect.anchorMin = Vector2.zero;
        healthBarFillRect.anchorMax = Vector2.one;
        healthBarFillRect.offsetMin = Vector2.zero;
        healthBarFillRect.offsetMax = Vector2.zero;
        
        healthBarFill = healthBarFillGO.AddComponent<Image>();
        healthBarFill.color = healthBarColor;
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillAmount = 1f;
        
        healthBarUI = healthBarBGO;
        
        Debug.Log("UIManager: Created health UI");
    }
    
    void CreateCheckpointMessageUI()
    {
        // Ensure canvas exists
        if (mainCanvas == null)
        {
            Debug.LogError("UIManager: Cannot create checkpoint message UI - Canvas is null");
            return;
        }
        
        // Create checkpoint message UI GameObject
        checkpointMessageUI = new GameObject("CheckpointMessageUI");
        checkpointMessageUI.transform.SetParent(mainCanvas.transform, false);
        
        // Set up RectTransform for center positioning
        RectTransform rect = checkpointMessageUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(400, 80);
        rect.anchoredPosition = new Vector2(0, 100);
        
        // Add background
        checkpointMessageBackground = checkpointMessageUI.AddComponent<Image>();
        checkpointMessageBackground.color = checkpointBackgroundColor;
        
        // Create text
        GameObject textGO = new GameObject("CheckpointMessageText");
        textGO.transform.SetParent(checkpointMessageUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        checkpointMessageText = textGO.AddComponent<Text>();
        checkpointMessageText.text = "Checkpoint Activated!";
        checkpointMessageText.fontSize = 20;
        checkpointMessageText.color = checkpointTextColor;
        checkpointMessageText.alignment = TextAnchor.MiddleCenter;
        checkpointMessageText.fontStyle = FontStyle.Bold;
        
        try
        {
            checkpointMessageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch
        {
            Debug.Log("UIManager: Using default font for checkpoint message text");
        }
        
        // Hide initially
        checkpointMessageUI.SetActive(false);
        
        Debug.Log("UIManager: Created checkpoint message UI");
    }
    
    public void ShowCheckpointMessage(string message, float duration = 3f)
    {
        if (checkpointMessageUI != null && checkpointMessageText != null)
        {
            checkpointMessageText.text = string.Format(checkpointMessageFormat, message);
            checkpointMessageUI.SetActive(true);
            
            // Hide the message after duration
            StartCoroutine(HideCheckpointMessageAfterDelay(duration));
            
            Debug.Log($"UIManager: Showing checkpoint message: {message}");
        }
        else
        {
            Debug.LogWarning("UIManager: Checkpoint message UI not found");
        }
    }
    
    System.Collections.IEnumerator HideCheckpointMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (checkpointMessageUI != null)
        {
            checkpointMessageUI.SetActive(false);
            Debug.Log("UIManager: Hidden checkpoint message");
        }
    }
    
    public void UpdateCoinUI()
    {
        if (coinText != null)
        {
            if (coinManager != null)
            {
                coinText.text = string.Format(coinFormat, coinManager.currentCoins);
                Debug.Log($"UIManager: Updated coin UI to {coinManager.currentCoins}/10");
            }
            else
            {
                // Fallback when coin manager is not available
                coinText.text = string.Format(coinFormat, 0);
                Debug.LogWarning("UIManager: CoinManager not found, using fallback values");
            }
        }
        else
        {
            Debug.LogWarning("UIManager: Coin text element not found");
        }
    }
    
    public void UpdateHealthUI()
    {
        if (healthText != null && healthBarFill != null)
        {
            if (healthManager != null)
            {
                // Update health text
                healthText.text = string.Format(healthFormat, Mathf.RoundToInt(healthManager.CurrentHealth), Mathf.RoundToInt(healthManager.MaxHealth));
                
                // Update health bar fill amount
                float healthPercentage = healthManager.HealthPercentage / 100f;
                healthBarFill.fillAmount = healthPercentage;
                
                // Change color based on health level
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
                
                // Show death state
                if (healthManager.IsDead)
                {
                    healthText.text = "DEAD - Restarting...";
                    healthText.color = Color.red;
                    healthBarFill.fillAmount = 0f;
                }
                
                Debug.Log($"UIManager: Updated health UI to {healthManager.CurrentHealth}/{healthManager.MaxHealth}");
            }
            else
            {
                // Fallback when health manager is not available
                healthText.text = string.Format(healthFormat, 100, 100);
                healthBarFill.fillAmount = 1f;
                healthBarFill.color = healthBarColor;
                healthText.color = healthTextColor;
                Debug.LogWarning("UIManager: HealthManager not found, using fallback values");
            }
        }
        else
        {
            Debug.LogWarning("UIManager: Health UI elements not found");
        }
    }
    
    void UpdateDoorPromptContent()
    {
        if (doorPromptText == null || doorPromptBackground == null || levelDoor == null) return;
        
        bool canInteract = levelDoor.CanInteract();
        
        if (canInteract)
        {
            doorPromptText.text = unlockedMessage.Replace("E", interactKey.ToString());
            doorPromptText.color = unlockedTextColor;
            doorPromptBackground.color = unlockedBackgroundColor;
        }
        else
        {
            doorPromptText.text = lockedMessage;
            doorPromptText.color = lockedTextColor;
            doorPromptBackground.color = lockedBackgroundColor;
        }
    }
    
    void SetDoorPromptVisible(bool visible)
    {
        if (doorPromptUI != null)
        {
            doorPromptUI.SetActive(visible);
            doorPromptVisible = visible;
            Debug.Log($"UIManager: Door prompt visible = {visible}");
        }
    }
    
    // Public methods for other scripts to call
    public void RefreshUI()
    {
        UpdateCoinUI();
        UpdateHealthUI();
        if (doorPromptVisible)
        {
            UpdateDoorPromptContent();
        }
    }
    
    public void RefreshComponentReferences()
    {
        if (coinManager == null)
        {
            coinManager = FindFirstObjectByType<CoinManager>();
            Debug.Log("UIManager: Refreshed CoinManager reference");
        }
        
        if (levelDoor == null)
        {
            levelDoor = FindFirstObjectByType<LevelDoor>();
            Debug.Log("UIManager: Refreshed LevelDoor reference");
        }
        
        if (healthManager == null)
        {
            healthManager = FindFirstObjectByType<HealthManager>();
            Debug.Log("UIManager: Refreshed HealthManager reference");
        }
    }
    
    [ContextMenu("Debug UI")]
    public void DebugUI()
    {
        Debug.Log("=== UIManager Debug ===");
        Debug.Log($"Main Canvas: {(mainCanvas != null ? mainCanvas.name : "NULL")}");
        Debug.Log($"Coin UI: {(coinUI != null ? coinUI.name : "NULL")}");
        Debug.Log($"Health UI: {(healthUI != null ? healthUI.name : "NULL")}");
        Debug.Log($"Door Prompt UI: {(doorPromptUI != null ? doorPromptUI.name : "NULL")}");
        Debug.Log($"Coin Manager: {(coinManager != null ? coinManager.name : "NULL")}");
        Debug.Log($"Health Manager: {(healthManager != null ? healthManager.name : "NULL")}");
        Debug.Log($"Level Door: {(levelDoor != null ? levelDoor.name : "NULL")}");
        Debug.Log($"Door Prompt Visible: {doorPromptVisible}");
        Debug.Log("======================");
    }
    
    [ContextMenu("Fix UI Positioning")]
    public void FixUIPositioning()
    {
        Debug.Log("UIManager: Fixing UI positioning...");
        
        // Clean up any misplaced UI elements
        ForceCleanupExistingUI();
        
        // Ensure our UI elements are in the correct position
        if (coinUI != null)
        {
            RectTransform rect = coinUI.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(1, 1);
                rect.anchorMax = new Vector2(1, 1);
                rect.anchoredPosition = new Vector2(-30, -30);
                Debug.Log("UIManager: Fixed coin UI position to top-right");
            }
        }
        
        if (healthUI != null)
        {
            RectTransform rect = healthUI.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(10, -10);
                Debug.Log("UIManager: Fixed health UI position to top-left");
            }
        }
        
        if (doorPromptUI != null)
        {
            RectTransform rect = doorPromptUI.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(0, 200);
                Debug.Log("UIManager: Fixed door prompt UI position to center");
            }
        }
        
        Debug.Log("UIManager: UI positioning fix complete!");
    }
    
    [ContextMenu("Force Recreate UI")]
    public void ForceRecreateUI()
    {
        Debug.Log("UIManager: Force recreating UI...");
        
        // Destroy existing UI elements
        if (coinUI != null) DestroyImmediate(coinUI);
        if (healthUI != null) DestroyImmediate(healthUI);
        if (doorPromptUI != null) DestroyImmediate(doorPromptUI);
        
        // Reset references
        coinUI = null;
        healthUI = null;
        doorPromptUI = null;
        coinText = null;
        healthText = null;
        doorPromptText = null;
        healthBarFill = null;
        doorPromptBackground = null;
        
        // Recreate UI elements
        CreateUIElements();
        
        Debug.Log("UIManager: UI recreation complete!");
    }
    
    [ContextMenu("Restore Missing UI")]
    public void RestoreMissingUI()
    {
        Debug.Log("UIManager: Restoring missing UI elements...");
        
        // Ensure canvas exists
        EnsureCanvasExists();
        
        // Refresh component references
        RefreshComponentReferences();
        
        // Create any missing UI elements
        CreateUIElements();
        
        // Update UI
        RefreshUI();
        
        Debug.Log("UIManager: UI restoration complete!");
    }
    
    void CreateUIElements()
    {
        // Create coin UI if it doesn't exist
        if (coinUI == null)
        {
            CreateCoinUI();
        }
        
        // Create door prompt UI if it doesn't exist
        if (doorPromptUI == null)
        {
            CreateDoorPromptUI();
        }
        
        // Create health UI if it doesn't exist
        if (healthUI == null)
        {
            CreateHealthUI();
        }
        
        // Create checkpoint message UI if it doesn't exist
        if (checkpointMessageUI == null)
        {
            CreateCheckpointMessageUI();
        }
    }
}
