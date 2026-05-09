using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("Coins")]
    public int totalCoins = 0;
    public int coinsThisRun = 0;

    void Awake()
    {
        // Singleton that persists between scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // Load saved coins from previous sessions
        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        Debug.Log("Loaded total coins: " + totalCoins);
    }

    public void AddCoins(int amount)
    {
        coinsThisRun += amount;
        totalCoins += amount;
        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        Debug.Log("Coins this run: " + coinsThisRun + " | Total: " + totalCoins);
    }

    public bool SpendCoins(int amount)
    {
        if (totalCoins >= amount)
        {
            totalCoins -= amount;
            PlayerPrefs.SetInt("TotalCoins", totalCoins);
            Debug.Log("Spent " + amount + " coins. Remaining: " + totalCoins);
            return true;
        }
        Debug.Log("Not enough coins!");
        return false;
    }

    public void ResetRunCoins()
    {
        coinsThisRun = 0;
    }

    public int GetTotalCoins() { return totalCoins; }
    public int GetRunCoins() { return coinsThisRun; }
}