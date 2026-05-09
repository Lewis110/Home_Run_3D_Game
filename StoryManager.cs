using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    [Header("UI References")]
    public TextMeshProUGUI storyText;
    public GameObject storyPanel;
    public TextMeshProUGUI deathMessageText;

    [Header("Display Settings")]
    public float displayDuration = 6f;
    public float fadeDuration = 1f;

    // Zone messages
    private List<string> zone1Messages = new List<string>()
    {
        "Where... where is this place?",
        "The city smells wrong. Too loud. Too bright.",
        "He remembered a door. A red door. Was it red?",
        "Cars. Horns. Keep moving.",
        "Someone called his name once... from far away..."
    };

    private List<string> zone2Messages = new List<string>()
    {
        "The grass. He knew grass. Soft under tired paws.",
        "A child laughed somewhere nearby. Like the one who fed him...",
        "The park fountain. He'd been here before. Before everything changed.",
        "The smell of rain on leaves. Almost familiar.",
        "Keep going. Something is pulling him forward."
    };

    private List<string> zone3Messages = new List<string>()
    {
        "These streets. He'd walked them a thousand times.",
        "Number 14... no. Number 24. The yellow house.",
        "His bowl would be full. It was always full.",
        "She always left the window open for him.",
        "So close. Every bone in his body knows it."
    };

    private List<string> zone4Messages = new List<string>()
    {
        "There. THERE.",
        "Run. Just run.",
        "Don't stop now.",
        "Almost.",
        "Home."
    };

    private List<string> deathMessages = new List<string>()
    {
        "The memory faded...\nBut Whiskers never gave up.",
        "Whiskers needs his rest...\n he needs his rest",
        "The city was cruel.\nBut home was worth it.",
        "Try again.\nThe door is still there.",
        "Every cat has nine lives.\nUse them.",
        "The night grew darker.\nBut so did his determination.",
        "So close...\nWhiskers picks himself up."
    };

    // State
    private float nextMessageDistance = 0f;
    private float messageInterval = 150f;
    private int lastDeathMessageIndex = -1;
    private bool isDisplaying = false;
    private float displayStartTime = 0f;
    private CanvasGroup canvasGroup;
    private Transform playerTransform;

    // Personal best
    private float personalBest = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        personalBest = PlayerPrefs.GetFloat("PersonalBest", 0f);
    }

    void Start()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            playerTransform = player.transform;

        if (storyPanel != null)
        {
            canvasGroup = storyPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = storyPanel.AddComponent<CanvasGroup>();
            storyPanel.SetActive(false);
        }

        // Opening message
        ShowMessage(zone1Messages[Random.Range(0, zone1Messages.Count)]);
        nextMessageDistance = messageInterval;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;
        UIManager ui = UIManager.Instance;
        if (ui != null && ui.mainMenuPanel != null && ui.mainMenuPanel.activeSelf) return;
        if (playerTransform == null) return;

        float distance = playerTransform.position.z;

        // Update personal best
        if (distance > personalBest)
        {
            personalBest = distance;
            PlayerPrefs.SetFloat("PersonalBest", personalBest);
        }

        // Trigger next message based on distance
        if (distance >= nextMessageDistance)
        {
            ShowZoneMessage(distance);
            nextMessageDistance += messageInterval;
        }

        if (isDisplaying)
            HandleFade();
    }

    void ShowZoneMessage(float distance)
    {
        List<string> pool;

        if (distance < 300f)
            pool = zone1Messages;
        else if (distance < 600f)
            pool = zone2Messages;
        else if (distance < 900f)
            pool = zone3Messages;
        else
            pool = zone4Messages;

        // Adjust display speed based on zone — faster and more urgent later
        if (distance >= 900f)
        {
            displayDuration = 2.5f;
            fadeDuration = 0.5f;
        }
        else if (distance >= 600f)
        {
            displayDuration = 3f;
            fadeDuration = 0.8f;
        }
        else
        {
            displayDuration = 4f;
            fadeDuration = 1f;
        }

        ShowMessage(pool[Random.Range(0, pool.Count)]);
    }

    void HandleFade()
    {
        if (canvasGroup == null) return;

        float elapsed = Time.time - displayStartTime;

        if (elapsed < fadeDuration)
        {
            canvasGroup.alpha = elapsed / fadeDuration;
        }
        else if (elapsed < displayDuration - fadeDuration)
        {
            canvasGroup.alpha = 1f;
        }
        else if (elapsed < displayDuration)
        {
            float fadeOut = (elapsed - (displayDuration - fadeDuration)) / fadeDuration;
            canvasGroup.alpha = 1f - fadeOut;
        }
        else
        {
            canvasGroup.alpha = 0f;
            isDisplaying = false;
            if (storyPanel != null)
                storyPanel.SetActive(false);
        }
    }

    public void ShowMessage(string message)
    {
        if (storyPanel == null || storyText == null) return;

        storyText.text = message;
        storyPanel.SetActive(true);
        isDisplaying = true;
        displayStartTime = Time.time;
    }

    // Called by GameManager on death
    public string GetDeathMessage(float distance)
    {
        // Never repeat last death message
        int index;
        do
        {
            index = Random.Range(0, deathMessages.Count);
        }
        while (index == lastDeathMessageIndex);

        lastDeathMessageIndex = index;

        // Append personal best if it was beaten
        string message = deathMessages[index];
        if (distance >= personalBest - 1f)
            message += "\nNew best: " + Mathf.FloorToInt(distance) + "m";

        return message;
    }
}