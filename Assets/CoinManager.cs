using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    [Header("Coin Settings")]
    public int totalCoins = 10;
    public int currentCoins = 0;
    
    [Header("UI Elements")]
    public Text coinText;
    public Image coinIcon;
    public GameObject coinUI;
    
    [Header("UI Animation")]
    public bool animateOnCollect = true;
    public float animationDuration = 0.5f;
    public float scaleMultiplier = 1.2f;
    
    private Vector3 originalScale;
    private bool isAnimating = false;
    
    void Start()
    {
        currentCoins = 0;
        UpdateUI();
        
        if (coinText != null)
        {
            originalScale = coinText.transform.localScale;
        }
    }
    
    public void AddCoin(int value)
    {
        currentCoins += value;
        currentCoins = Mathf.Clamp(currentCoins, 0, totalCoins);
        
        UpdateUI();
        
        if (animateOnCollect)
        {
            StartCoroutine(AnimateCoinUI());
        }
        
        Debug.Log($"Coin collected! {currentCoins}/{totalCoins}");
        
        // Check if all coins are collected
        if (currentCoins >= totalCoins)
        {
            AllCoinsCollected();
        }
    }
    
    public void UpdateUI()
    {
        // Check which scene we're in to determine which UI manager to use
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        
        if (currentScene == "Level2")
        {
            // In Level 2, use Level2UIManager
            Level2UIManager level2UI = Level2UIManager.Instance;
            if (level2UI != null)
            {
                level2UI.UpdateCoinUI();
                Debug.Log($"CoinManager: Updated Level2UI to {currentCoins}/{totalCoins}");
            }
            else
            {
                Debug.LogWarning("CoinManager: No Level2UIManager found in Level2!");
            }
        }
        else
        {
            // In other scenes (like Level1), use original UIManager
            UIManager uiManager = UIManager.Instance;
            if (uiManager != null)
            {
                uiManager.UpdateCoinUI();
                Debug.Log($"CoinManager: Updated UIManager to {currentCoins}/{totalCoins}");
            }
            else
            {
                Debug.LogWarning("CoinManager: No UIManager found!");
            }
        }
    }
    
    System.Collections.IEnumerator AnimateCoinUI()
    {
        if (isAnimating || coinText == null) yield break;
        
        isAnimating = true;
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / animationDuration;
            
            // Scale up then down
            float scale = Mathf.Lerp(1f, scaleMultiplier, Mathf.Sin(progress * Mathf.PI));
            coinText.transform.localScale = originalScale * scale;
            
            yield return null;
        }
        
        coinText.transform.localScale = originalScale;
        isAnimating = false;
    }
    
    void AllCoinsCollected()
    {
        Debug.Log("All coins collected! Level complete!");
        
        // Play victory sound
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.PlaySFX("Victory");
        }
        
        // You can add additional rewards or effects here
        // For example, unlock a bonus, give extra points, etc.
    }
    
    public float GetCollectionPercentage()
    {
        return (float)currentCoins / totalCoins;
    }
    
    public bool AreAllCoinsCollected()
    {
        return currentCoins >= totalCoins;
    }
    
    // Reset coins (useful for restarting level)
    public void ResetCoins()
    {
        currentCoins = 0;
        UpdateUI();
    }
}
