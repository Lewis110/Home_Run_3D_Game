using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("State")]
    public bool isGameOver = false;
    public float distanceTravelled = 0f;
    public int score = 0;

    private Transform playerTransform;
    private PlayerController playerController;

    void Awake()
    {
        // Singleton so any script can call GameManager.Instance
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
            playerTransform = playerController.transform;
    }

    void Update()
    {
        if (isGameOver) return;

        // Track distance
        if (playerTransform != null)
            distanceTravelled = playerTransform.position.z;
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }

    public void OnPlayerDeath()
    {
        isGameOver = true;

        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            // Pass death message from StoryManager
            string deathMsg = "";
            if (StoryManager.Instance != null)
                deathMsg = StoryManager.Instance.GetDeathMessage(distanceTravelled);

            uiManager.ShowGameOver(deathMsg);
        }
    }
}