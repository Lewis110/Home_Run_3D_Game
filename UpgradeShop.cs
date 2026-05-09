using UnityEngine;

public class UpgradeShop : MonoBehaviour
{
    public static UpgradeShop Instance;

    // Upgrade costs
    [Header("Upgrade Costs")]
    public int highJumpDuration1Cost = 50;
    public int highJumpDuration2Cost = 150;
    public int yarnDuration1Cost = 50;
    public int yarnDuration2Cost = 150;
    public int extraLifeCost = 200;
    public int invincibilityBoostCost = 100;

    // Track which upgrades are purchased
    [Header("Upgrade State")]
    public bool highJumpUpgrade1 = false;
    public bool highJumpUpgrade2 = false;
    public bool yarnUpgrade1 = false;
    public bool yarnUpgrade2 = false;
    public bool extraLifeUpgrade = false;
    public bool invincibilityUpgrade = false;

    private PowerUpManager powerUpManager;
    private PlayerController playerController;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Load saved upgrades
        LoadUpgrades();
    }

    void Start()
    {
        powerUpManager = FindObjectOfType<PowerUpManager>();
        playerController = FindObjectOfType<PlayerController>();

        if (powerUpManager == null)
            Debug.Log("PowerUpManager not found in UpgradeShop!");
        else
            Debug.Log("PowerUpManager found, applying upgrades");

        ApplyAllUpgrades();
    }

    void ApplyAllUpgrades()
    {
        if (powerUpManager == null || playerController == null)
        {
            Debug.Log("Cannot apply upgrades - missing references!");
            return;
        }

        if (highJumpUpgrade1)
        {
            powerUpManager.highJumpDuration += 2f;
            Debug.Log("Applied HJ Upgrade 1, duration: " + powerUpManager.highJumpDuration);
        }
        if (highJumpUpgrade2)
        {
            powerUpManager.highJumpDuration += 4f;
            Debug.Log("Applied HJ Upgrade 2, duration: " + powerUpManager.highJumpDuration);
        }
        if (yarnUpgrade1)
        {
            powerUpManager.grappleDuration += 2f;
            Debug.Log("Applied Yarn Upgrade 1");
        }
        if (yarnUpgrade2)
        {
            powerUpManager.grappleDuration += 4f;
            Debug.Log("Applied Yarn Upgrade 2");
        }
        if (extraLifeUpgrade)
        {
            playerController.maxLives++;
            Debug.Log("Applied extra life, maxLives: " + playerController.maxLives);
        }
        if (invincibilityUpgrade)
        {
            playerController.invincibilityDuration += 1f;
            Debug.Log("Applied invincibility boost");
        }
    }

    // -----------------------------------------------
    // Purchase Methods — called by UI buttons
    // -----------------------------------------------
    public bool PurchaseHighJumpDuration1()
    {
        if (highJumpUpgrade1) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(highJumpDuration1Cost))
        {
            highJumpUpgrade1 = true;
            powerUpManager.highJumpDuration += 2f;
            SaveUpgrades();
            Debug.Log("High Jump Duration I purchased!");
            return true;
        }
        return false;
    }

    public bool PurchaseHighJumpDuration2()
    {
        if (!highJumpUpgrade1) { Debug.Log("Unlock tier 1 first!"); return false; }
        if (highJumpUpgrade2) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(highJumpDuration2Cost))
        {
            highJumpUpgrade2 = true;
            powerUpManager.highJumpDuration += 4f;
            SaveUpgrades();
            Debug.Log("High Jump Duration II purchased!");
            return true;
        }
        return false;
    }

    public bool PurchaseYarnDuration1()
    {
        if (yarnUpgrade1) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(yarnDuration1Cost))
        {
            yarnUpgrade1 = true;
            powerUpManager.grappleDuration += 2f;
            SaveUpgrades();
            Debug.Log("Yarn Duration I purchased!");
            return true;
        }
        return false;
    }

    public bool PurchaseYarnDuration2()
    {
        if (!yarnUpgrade1) { Debug.Log("Unlock tier 1 first!"); return false; }
        if (yarnUpgrade2) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(yarnDuration2Cost))
        {
            yarnUpgrade2 = true;
            powerUpManager.grappleDuration += 4f;
            SaveUpgrades();
            Debug.Log("Yarn Duration II purchased!");
            return true;
        }
        return false;
    }

    public bool PurchaseExtraLife()
    {
        if (extraLifeUpgrade) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(extraLifeCost))
        {
            extraLifeUpgrade = true;
            playerController.maxLives++;
            SaveUpgrades();
            Debug.Log("Extra starting life purchased!");
            return true;
        }
        return false;
    }

    public bool PurchaseInvincibilityBoost()
    {
        if (invincibilityUpgrade) { Debug.Log("Already purchased!"); return false; }
        if (CoinManager.Instance.SpendCoins(invincibilityBoostCost))
        {
            invincibilityUpgrade = true;
            playerController.invincibilityDuration += 1f;
            SaveUpgrades();
            Debug.Log("Invincibility boost purchased!");
            return true;
        }
        return false;
    }

    // -----------------------------------------------
    // Save/Load using PlayerPrefs
    // -----------------------------------------------
    void SaveUpgrades()
    {
        PlayerPrefs.SetInt("HJUpgrade1", highJumpUpgrade1 ? 1 : 0);
        PlayerPrefs.SetInt("HJUpgrade2", highJumpUpgrade2 ? 1 : 0);
        PlayerPrefs.SetInt("YarnUpgrade1", yarnUpgrade1 ? 1 : 0);
        PlayerPrefs.SetInt("YarnUpgrade2", yarnUpgrade2 ? 1 : 0);
        PlayerPrefs.SetInt("ExtraLife", extraLifeUpgrade ? 1 : 0);
        PlayerPrefs.SetInt("InvincibilityUpgrade", invincibilityUpgrade ? 1 : 0);
    }

    void LoadUpgrades()
    {
        highJumpUpgrade1 = PlayerPrefs.GetInt("HJUpgrade1", 0) == 1;
        highJumpUpgrade2 = PlayerPrefs.GetInt("HJUpgrade2", 0) == 1;
        yarnUpgrade1 = PlayerPrefs.GetInt("YarnUpgrade1", 0) == 1;
        yarnUpgrade2 = PlayerPrefs.GetInt("YarnUpgrade2", 0) == 1;
        extraLifeUpgrade = PlayerPrefs.GetInt("ExtraLife", 0) == 1;
        invincibilityUpgrade = PlayerPrefs.GetInt("InvincibilityUpgrade", 0) == 1;
    }

    
}