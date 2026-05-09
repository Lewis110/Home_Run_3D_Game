using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD References")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI powerUpText;
    public Slider xpBar;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI statsText;

    [Header("Shop Panel")]
    public GameObject shopPanel;
    public TextMeshProUGUI shopCoinText;
    
    [Header("Main Menu Panel")]
    public GameObject mainMenuPanel;

    // References
    private PlayerController playerController;
    private XPManager xpManager;
    private CoinManager coinManager;
    private PowerUpManager powerUpManager;
    private GameManager gameManager;
    private UpgradeShop upgradeShop;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        xpManager = FindObjectOfType<XPManager>();
        coinManager = FindObjectOfType<CoinManager>();
        powerUpManager = FindObjectOfType<PowerUpManager>();
        gameManager = FindObjectOfType<GameManager>();
        upgradeShop = FindObjectOfType<UpgradeShop>();

        // Hide panels at start
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    void Update()
    {
        UpdateLives();
        UpdateLevel();
        UpdateXPBar();
        UpdateScore();
        UpdateCoins();
        UpdateDistance();
        UpdatePowerUp();
        // Fade in game over panel
    if (isFadingIn && gameOverCanvasGroup != null)
    {
        float elapsed = Time.time - fadeStartTime;
        gameOverCanvasGroup.alpha = Mathf.Clamp01(elapsed / gameOverFadeDuration);

        if (elapsed >= gameOverFadeDuration)
        {
            gameOverCanvasGroup.alpha = 1f;
            isFadingIn = false;
        }
    }
    }

    // -----------------------------------------------
    // HUD Updates
    // -----------------------------------------------
    void UpdateLives()
    {
        if (playerController == null || livesText == null) return;
        livesText.text = "Lives: " + playerController.GetLives();
    }

    void UpdateLevel()
    {
        if (xpManager == null || levelText == null) return;
        levelText.text = "Level " + xpManager.GetCurrentLevel();
    }

    void UpdateXPBar()
    {
        if (xpManager == null || xpBar == null) return;
        xpBar.value = xpManager.GetXPProgress();
    }

    void UpdateScore()
    {
        if (gameManager == null || scoreText == null) return;
        scoreText.text = "Score: " + gameManager.score;
    }

    void UpdateCoins()
    {
        if (coinManager == null || coinText == null) return;
        coinText.text = "Coins: " + coinManager.GetTotalCoins();
    }

    void UpdateDistance()
    {
        if (playerController == null || distanceText == null) return;
        int distance = Mathf.FloorToInt(playerController.transform.position.z);
        distanceText.text = distance + "m";
    }

    void UpdatePowerUp()
    {
        if (powerUpManager == null || powerUpText == null) return;

        if (powerUpManager.activePowerUp == PowerUpManager.PowerUpType.None)
        {
            powerUpText.text = "";
            return;
        }

        float remaining = powerUpManager.GetRemainingTime();
        string label = "";

        switch (powerUpManager.activePowerUp)
        {
            case PowerUpManager.PowerUpType.HighJump:
                label = "HIGH JUMP";
                break;
            case PowerUpManager.PowerUpType.Yarn:
                label = "YARN GRAPPLE";
                break;
        }

        powerUpText.text = label + " " + remaining.ToString("F1") + "s";
    }

    // -----------------------------------------------
    // Game Over Panel
    // -----------------------------------------------
    [Header("Game Over Elements")]
    public TextMeshProUGUI deathMessageText;
    public TextMeshProUGUI gameOverDistanceText;
    public TextMeshProUGUI personalBestText;

    private CanvasGroup gameOverCanvasGroup;
    private bool isFadingIn = false;
    private float fadeStartTime = 0f;
    private float gameOverFadeDuration = 1.5f;

    public void ShowGameOver(string deathMessage = "")
    {
        if (gameOverPanel == null) return;

        gameOverPanel.SetActive(true);

        // Set up canvas group for fade
        gameOverCanvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
        if (gameOverCanvasGroup == null)
            gameOverCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();

        gameOverCanvasGroup.alpha = 0f;
        isFadingIn = true;
        fadeStartTime = Time.time;

        // Death message
        if (deathMessageText != null)
            deathMessageText.text = deathMessage != "" 
                ? deathMessage 
                : "The memory faded...";

        // Distance line
        if (gameOverDistanceText != null)
        {
            int distance = playerController != null
                ? Mathf.FloorToInt(playerController.transform.position.z) : 0;
            gameOverDistanceText.text = "Whiskers made it " + distance + "m";
        }

        // Personal best
        float best = PlayerPrefs.GetFloat("PersonalBest", 0f);
        if (personalBestText != null)
        {
            int distance = playerController != null
                ? Mathf.FloorToInt(playerController.transform.position.z) : 0;

            if (distance >= best - 1f && distance > 0)
                personalBestText.text = "A new memory — " + distance + "m";
            else
                personalBestText.text = "Best memory: " + Mathf.FloorToInt(best) + "m";
        }
    }

    // -----------------------------------------------
    // Shop Panel
    // -----------------------------------------------
    public void ShowShop()
    {
        if (shopPanel == null) return;
        shopPanel.SetActive(true);
        UpdateShopCoins();
    }

    public void HideShop()
    {
        if (shopPanel == null) return;
        shopPanel.SetActive(false);
    }

    void UpdateShopCoins()
    {
        if (shopCoinText != null && coinManager != null)
            shopCoinText.text = "Coins: " + coinManager.GetTotalCoins();
    }

    // -----------------------------------------------
    // Shop Button Handlers
    // -----------------------------------------------
    public void OnHJUpgrade1Clicked()
    {
        if (upgradeShop.PurchaseHighJumpDuration1())
            UpdateShopCoins();
    }

    public void OnHJUpgrade2Clicked()
    {
        if (upgradeShop.PurchaseHighJumpDuration2())
            UpdateShopCoins();
    }

    public void OnYarnUpgrade1Clicked()
    {
        if (upgradeShop.PurchaseYarnDuration1())
            UpdateShopCoins();
    }

    public void OnYarnUpgrade2Clicked()
    {
        if (upgradeShop.PurchaseYarnDuration2())
            UpdateShopCoins();
    }

    public void OnExtraLifeClicked()
    {
        if (upgradeShop.PurchaseExtraLife())
            UpdateShopCoins();
    }

    public void OnInvincibilityClicked()
    {
        if (upgradeShop.PurchaseInvincibilityBoost())
            UpdateShopCoins();
    }

    // -----------------------------------------------
    // Restart
    // -----------------------------------------------
    public void OnRestartClicked()
    {
        isFadingIn = false;
        if (gameOverCanvasGroup != null)
            gameOverCanvasGroup.alpha = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    // -----------------------------------------------
    // Main Menu
    public void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    public void HideMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
    }

    public void OnPlayClicked()
    {
        Debug.Log("Play clicked!");

        HideMainMenu();
        Debug.Log("Menu hidden: " + !mainMenuPanel.activeSelf);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGameOver = false;
            GameManager.Instance.score = 0;
            Debug.Log("GameManager reset!");
        }
        else
        {
            Debug.Log("GameManager.Instance is NULL!");
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.isAlive = true;
            Debug.Log("Player isAlive set to true!");
        }
        else
        {
            Debug.Log("PlayerController not found!");
        }

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayMusicForEnvironment(0);
    }

    public void OnSaveClicked()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame();
            Debug.Log("Game saved from menu!");
        }
    }

    public void OnQuitClicked()
    {
        Debug.Log("Resting a while...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}