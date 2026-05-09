using UnityEngine;

public class XPManager : MonoBehaviour
{
    public static XPManager Instance;

    [Header("XP Settings")]
    public int currentXP = 0;
    public int currentLevel = 1;
    public int xpPerLevel = 100;
    public int maxLevel = 5;

    [Header("XP Rewards")]
    public int xpPerFish = 10;
    public int xpPerPowerUp = 15;
    public int xpPerCoin = 2;
    public int xpPer10Metres = 1;

    [Header("Level Rewards")]
    public float speedIncreasePerLevel = 2f;
    public float invincibilityBonusPerLevel = 0.5f;

    // References
    private PlayerController playerController;
    private PowerUpManager powerUpManager;
    private float lastDistanceChecked = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        powerUpManager = FindObjectOfType<PowerUpManager>();
    }

    void Update()
    {
        if (playerController == null) return;
        HandleDistanceXP();
    }

    void HandleDistanceXP()
    {
        float distance = playerController.transform.position.z;

        if (distance - lastDistanceChecked >= 10f)
        {
            AddXP(xpPer10Metres);
            lastDistanceChecked = distance;
        }
    }

    public void AddXP(int amount)
    {
        if (currentLevel >= maxLevel) return;

        currentXP += amount;
        Debug.Log("XP: " + currentXP + "/" + GetXPForNextLevel());

        // Check for level up
        while (currentXP >= GetXPForNextLevel() && currentLevel < maxLevel)
        {
            currentXP -= GetXPForNextLevel();
            LevelUp();
        }
    }

    void LevelUp()
    {
        currentLevel++;
        Debug.Log("LEVEL UP! Now level: " + currentLevel);
        ApplyLevelRewards();

        if (EnvironmentManager.Instance != null)
            EnvironmentManager.Instance.OnLevelChanged(currentLevel);
    }

    void ApplyLevelRewards()
    {
        if (playerController == null) return;

        // Increase forward speed
        playerController.forwardSpeed += speedIncreasePerLevel;
        Debug.Log("Speed increased to: " + playerController.forwardSpeed);

        // Apply level-specific rewards
        switch (currentLevel)
        {
            case 2:
                Debug.Log("Reward: Longer invincibility unlocked!");
                playerController.invincibilityDuration += invincibilityBonusPerLevel;
                break;
            case 3:
                Debug.Log("Reward: Extra life granted!");
                playerController.RestoreLife();
                break;
            case 4:
                Debug.Log("Reward: Power-up durations boosted!");
                powerUpManager.highJumpDuration += 2f;
                powerUpManager.grappleDuration += 2f;
                break;
            case 5:
                Debug.Log("Reward: Max level reached! Full speed boost!");
                playerController.forwardSpeed += speedIncreasePerLevel;
                break;
        }
    }

    public int GetXPForNextLevel()
    {
        return xpPerLevel * currentLevel;
    }

    // Called by collectibles
    public void OnFishCollected() { AddXP(xpPerFish); }
    public void OnPowerUpCollected() { AddXP(xpPerPowerUp); }
    public void OnCoinCollected() { AddXP(xpPerCoin); }

    // Getters for UI
    public int GetCurrentXP() { return currentXP; }
    public int GetCurrentLevel() { return currentLevel; }
    public float GetXPProgress() { return (float)currentXP / GetXPForNextLevel(); }
}