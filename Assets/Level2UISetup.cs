using UnityEngine;
using UnityEngine.UI;

public class Level2UISetup : MonoBehaviour
{
    [ContextMenu("Setup Level2 UI")]
    public void SetupLevel2UI()
    {
        // Find or create Canvas
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Create Health UI
        CreateHealthUI(canvas);
        
        // Create O2 UI
        CreateO2UI(canvas);
        
        // Create Coin UI
        CreateCoinUI(canvas);
        
        Debug.Log("Level2 UI setup complete!");
    }

    void CreateHealthUI(Canvas canvas)
    {
        GameObject healthUI = new GameObject("HealthUI");
        healthUI.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = healthUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);
        rect.sizeDelta = new Vector2(200, 60);
        
        Image bg = healthUI.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 0.95f);
        
        // Health Text
        GameObject textGO = new GameObject("HealthText");
        textGO.transform.SetParent(healthUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.5f);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        Text healthText = textGO.AddComponent<Text>();
        healthText.text = "Health: 100/100";
        healthText.fontSize = 16;
        healthText.color = Color.white;
        healthText.alignment = TextAnchor.MiddleLeft;
        
        // Health Bar
        GameObject barGO = new GameObject("HealthBar");
        barGO.transform.SetParent(healthUI.transform, false);
        
        RectTransform barRect = barGO.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 0);
        barRect.anchorMax = new Vector2(1, 0.5f);
        barRect.offsetMin = new Vector2(10, 5);
        barRect.offsetMax = new Vector2(-10, -5);
        
        Image barBg = barGO.AddComponent<Image>();
        barBg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        
        // Health Bar Fill
        GameObject fillGO = new GameObject("HealthBarFill");
        fillGO.transform.SetParent(barGO.transform, false);
        
        RectTransform fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        Image healthBarFill = fillGO.AddComponent<Image>();
        healthBarFill.color = Color.green;
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillAmount = 1f;
    }

    void CreateO2UI(Canvas canvas)
    {
        GameObject o2UI = new GameObject("O2UI");
        o2UI.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = o2UI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(250, -30);
        rect.sizeDelta = new Vector2(200, 60);
        
        Image bg = o2UI.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.2f, 0.3f, 0.95f);
        
        // O2 Text
        GameObject textGO = new GameObject("O2Text");
        textGO.transform.SetParent(o2UI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.5f);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        Text o2Text = textGO.AddComponent<Text>();
        o2Text.text = "O2: 100/100";
        o2Text.fontSize = 16;
        o2Text.color = new Color(0.2f, 0.6f, 1f, 1f);
        o2Text.alignment = TextAnchor.MiddleLeft;
        
        // O2 Bar
        GameObject barGO = new GameObject("O2Bar");
        barGO.transform.SetParent(o2UI.transform, false);
        
        RectTransform barRect = barGO.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 0);
        barRect.anchorMax = new Vector2(1, 0.5f);
        barRect.offsetMin = new Vector2(10, 5);
        barRect.offsetMax = new Vector2(-10, -5);
        
        Image barBg = barGO.AddComponent<Image>();
        barBg.color = new Color(0.05f, 0.1f, 0.15f, 0.8f);
        
        // O2 Bar Fill
        GameObject fillGO = new GameObject("O2BarFill");
        fillGO.transform.SetParent(barGO.transform, false);
        
        RectTransform fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        Image o2BarFill = fillGO.AddComponent<Image>();
        o2BarFill.color = new Color(0.2f, 0.6f, 1f, 1f);
        o2BarFill.type = Image.Type.Filled;
        o2BarFill.fillMethod = Image.FillMethod.Horizontal;
        o2BarFill.fillAmount = 1f;
    }

    void CreateCoinUI(Canvas canvas)
    {
        GameObject coinUI = new GameObject("CoinUI");
        coinUI.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = coinUI.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        rect.sizeDelta = new Vector2(150, 40);
        
        Image bg = coinUI.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.1f, 0.05f, 0.95f);
        
        // Coin Text
        GameObject textGO = new GameObject("CoinText");
        textGO.transform.SetParent(coinUI.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 5);
        textRect.offsetMax = new Vector2(-10, -5);
        
        Text coinText = textGO.AddComponent<Text>();
        coinText.text = "0/10";
        coinText.fontSize = 18;
        coinText.color = new Color(1f, 0.8f, 0.2f, 1f);
        coinText.alignment = TextAnchor.MiddleCenter;
    }
}
