using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SaveGame()
    {
        // Save coins
        PlayerPrefs.SetInt("TotalCoins", CoinManager.Instance.GetTotalCoins());

        // Save level and XP
        PlayerPrefs.SetInt("CurrentLevel", XPManager.Instance.GetCurrentLevel());
        PlayerPrefs.SetInt("CurrentXP", XPManager.Instance.GetCurrentXP());

        // Save upgrades (already handled by UpgradeShop)
        PlayerPrefs.Save();

        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        // Coins load automatically in CoinManager.Awake()
        // Upgrades load automatically in UpgradeShop.Awake()
        Debug.Log("Game loaded!");
    }
}