using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public enum PowerUpType { None, HighJump, Yarn, Fish, Coin }

    [Header("High Jump Settings")]
    public float highJumpMultiplier = 2f;
    public float highJumpDuration = 5f;

    [Header("Yarn Grapple Settings")]
    public float grappleCeilingY = 4f;
    public float grappleDuration = 5f;
    public float grappleLerpSpeed = 10f;

    // State
    public PowerUpType activePowerUp = PowerUpType.None;
    private float powerUpStartTime = 0f;
    private bool isGrappling = false;

    // References
    private PlayerController playerController;

    // Stored originals
    private float originalJumpForce;
    private float originalGravity;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        originalJumpForce = playerController.jumpForce;
        originalGravity = playerController.gravity;
    }

    void Update()
    {
        HandleActivePowerUp();
    }

    // -----------------------------------------------
    // Called by Collectible.cs on pickup
    // -----------------------------------------------
    public void ActivatePowerUp(PowerUpType type)
    {
        // Cancel current power-up cleanly before applying new one
        CancelCurrentPowerUp();

        activePowerUp = type;
        powerUpStartTime = Time.time;

        switch (type)
        {
            case PowerUpType.HighJump:
                ActivateHighJump();
                break;
            case PowerUpType.Yarn:
                ActivateYarn();
                break;
            case PowerUpType.Fish:
                ActivateFish();
                break;
            case PowerUpType.Coin:
                ActivateCoin();
                break;
        }

        Debug.Log("Power-up activated: " + type);
    }

    // -----------------------------------------------
    // High Jump
    // -----------------------------------------------
    void ActivateHighJump()
    {
        playerController.jumpForce = originalJumpForce * highJumpMultiplier;
        XPManager.Instance.OnPowerUpCollected();
        Debug.Log("High jump active! Jump force: " + playerController.jumpForce);
        PlaySound();
    }

    void DeactivateHighJump()
    {
        playerController.jumpForce = originalJumpForce;
        Debug.Log("High jump ended. Jump force restored.");
    }

    // -----------------------------------------------
    // Yarn Grapple
    // -----------------------------------------------
    void ActivateYarn()
    {
        isGrappling = true;
        playerController.SetIsGrappling(true);
        playerController.gravity = 0f;
        playerController.SetVerticalVelocity(0f);

        // Set the target Y on the PlayerController directly
        playerController.grappleTargetY = CalculateCeilingY() + 0.5f;
        XPManager.Instance.OnPowerUpCollected();

        Debug.Log("Yarn active! Target Y: " + playerController.grappleTargetY);
        PlaySound();
    }
    float CalculateCeilingY(){
    // Find all objects tagged Obstacle and get highest point
        float tallest = 2f; // fallback minimum
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        foreach (GameObject obs in obstacles)
        {
            Renderer r = obs.GetComponent<Renderer>();
            if (r != null && r.bounds.max.y > tallest)
                tallest = r.bounds.max.y;
        }

        return tallest;
    }

    void DeactivateYarn()
    {
        isGrappling = false;
        playerController.SetIsGrappling(false);
        playerController.gravity = originalGravity;
        Debug.Log("Yarn ended. Gravity restored.");
    }

    void ActivateFish()
    {
        playerController.RestoreLife();
        XPManager.Instance.OnFishCollected();
        Debug.Log("Fish collected! Life restored.");
        PlaySound();
    }

    void ActivateCoin()
    {
        if (CoinManager.Instance != null)
            CoinManager.Instance.AddCoins(1);
        else
            Debug.Log("CoinManager instance not found!");

        if (XPManager.Instance != null)
            XPManager.Instance.OnCoinCollected();

        activePowerUp = PowerUpType.None;
        Debug.Log("Coin collected!");
        PlaySound();
        
    }

    void PlaySound(){
        if (SoundManager.Instance != null)
        SoundManager.Instance.PlayCollect();
    }
    

    // -----------------------------------------------
    // Timer + Cleanup
    // -----------------------------------------------
    void HandleActivePowerUp()
    {
        if (activePowerUp == PowerUpType.None) return;

        float duration = activePowerUp == PowerUpType.HighJump
            ? highJumpDuration
            : grappleDuration;

        if (Time.time - powerUpStartTime >= duration)
        {
            CancelCurrentPowerUp();
        }
    }

    void CancelCurrentPowerUp()
    {
        switch (activePowerUp)
        {
            case PowerUpType.HighJump:
                DeactivateHighJump();
                break;
            case PowerUpType.Yarn:
                DeactivateYarn();
                break;
        }

        activePowerUp = PowerUpType.None;
    }

    // Public getter for UI later
    public float GetRemainingTime()
    {
        if (activePowerUp == PowerUpType.None) return 0f;
        float duration = activePowerUp == PowerUpType.HighJump
            ? highJumpDuration
            : grappleDuration;
        return Mathf.Max(0f, duration - (Time.time - powerUpStartTime));
    }

    public void SetIsGrappling(bool setGrapple){ this.isGrappling = setGrapple;}
}