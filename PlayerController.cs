using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 8f;
    public float laneDistance = 3.5f;
    public float laneSwitchSpeed = 10f;

    [Header("Jumping")]
    public float jumpForce = 7f;
    public float gravity = -20f;

    [Header("Health")]
    public int maxLives = 3;
    public float invincibilityDuration = 2f;

    [Header("State")]
    public bool isAlive = true;

    [Header("Knockback")]
    public float knockbackForce = 8f;
    public float knockbackDecay = 10f;

    [Header ("sliding")]
    public float slideDuration = 0.4f;
    public float returnDuration = 0.3f;


    // Private movement vars
    private int currentLane = 1;
    private float verticalVelocity = 0f;
    private bool isGrounded = false;
    private CharacterController cc;
    private Vector3 targetPosition;
    private Vector3 knockbackVelocity = Vector3.zero;
    private bool isSliding = false;
    private float slideStartTime = 0f;
    private bool isSlidingUp = false;
    private float returnStartTime = 0f;
    private bool isGrappling = false;
    public float grappleTargetY = 3f;
    public float grappleLerpSpeed = 10f;

   // Private health vars
    private int currentLives;
    private bool isInvincible = false;
    private float invincibilityStartTime = 0f;

    // Reference to GameManager
    private GameManager gameManager;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        targetPosition = transform.position;
        currentLives = maxLives;

        // Try singleton first, fall back to FindObjectOfType
        gameManager = GameManager.Instance ?? FindObjectOfType<GameManager>();

        if (gameManager == null)
            Debug.Log("GameManager still null after Start!");
        else
            Debug.Log("GameManager found successfully!");

        Debug.Log("Lives: " + currentLives);
    }

    void Update()
    {
        if (!isAlive)
        {
            Debug.Log("Not alive, returning");
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            Debug.Log("Game is over, returning");
            return;
        }

        UIManager ui = UIManager.Instance;
        if (ui != null && ui.mainMenuPanel != null && ui.mainMenuPanel.activeSelf)
        {
            Debug.Log("Main menu active, blocking movement");
            return;
        }

        HandleLaneInput();
        HandleJumpInput();
        HandleSlideInput();
        MovePlayer();
        HandleInvincibility();
    }

    void HandleLaneInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentLane > 0) currentLane--;
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentLane < 2) currentLane++;
        }

        float targetX = (currentLane - 1) * laneDistance;
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    void HandleJumpInput()
    {
        if (isGrappling) return; //this makes it so the grapple works 

        isGrounded = cc.isGrounded;

        if (isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            verticalVelocity = jumpForce;

        verticalVelocity += gravity * Time.deltaTime;
    }

    void MovePlayer()
    {
        float smoothX = Mathf.Lerp(
            transform.position.x,
            targetPosition.x,
            laneSwitchSpeed * Time.deltaTime
        );

        float verticalMovement;

        if (isGrappling)
        {
            // Wave motion calculated here where cc.Move is called
            float wave = Mathf.Sin(Time.time * 2f) * 0.2f;
            float targetY = grappleTargetY + wave;
            verticalMovement = (targetY - transform.position.y) * grappleLerpSpeed * Time.deltaTime;
        }
        else
        {
            verticalMovement = verticalVelocity * Time.deltaTime;
        }

        float currentForwardSpeed = knockbackVelocity.magnitude > 0.5f ? 0f : forwardSpeed;

        Vector3 move = new Vector3(
            smoothX - transform.position.x,
            verticalMovement,
            currentForwardSpeed * Time.deltaTime
        );

        move += knockbackVelocity * Time.deltaTime;

        knockbackVelocity = Vector3.Lerp(
            knockbackVelocity,
            Vector3.zero,
            knockbackDecay * Time.deltaTime
        );

        if (knockbackVelocity.magnitude < 0.01f)
            knockbackVelocity = Vector3.zero;

        cc.Move(move);
    }

    void HandleInvincibility()
    {
        if (!isInvincible) return;

        if (Time.time - invincibilityStartTime >= invincibilityDuration)
        {
            isInvincible = false;
            Debug.Log("Invincibility ended at: " + Time.time);
        }
    }

    void HandleSlideInput(){
        if(Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)){
            if (!isSliding && isGrounded)
            {
                isSliding = true;
                slideStartTime = Time.time;
            }
        }

        float progress = -1f; //placeholder bc floats cannot be null
        if(isSliding){
            progress = (Time.time - slideStartTime)/slideDuration;
            Quaternion startRotation = Quaternion.Euler(0, 0, 0);
            Quaternion targetRotation = Quaternion.Euler(90, 0, 0);
            transform.rotation = Quaternion.Slerp(
                startRotation, targetRotation, progress);


            //This will ednd the slide
            if (progress >= 1f){
                isSliding = false;
                isSlidingUp = true;
                returnStartTime = Time.time;
            }
        }
                
        if (isSlidingUp){
            float returnProgress = (Time.time -returnStartTime)/returnDuration;
            Quaternion startRotation = Quaternion.Euler(90, 0, 0);
            Quaternion targetRotation = Quaternion.Euler(0, -10, 0);
            transform.rotation = Quaternion.Slerp(
                startRotation, targetRotation, returnProgress);

            if (returnProgress >= 1f){
                isSlidingUp = false;
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }
    

    // Called automatically by CharacterController on collision
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacle"))
        {
            TakeHit();
        }
    }
    public void RestoreLife(){
        if(currentLives < maxLives){
            currentLives++;
            Debug.Log("Life Restored! Lives: " + currentLives);
        }
        else{
            Debug.Log("Already at max lives!");
        }
    }

    void ApplyKnockback()
    {
        knockbackVelocity = new Vector3(0, 10f, -40f);
    }
    // -----------------------------------------------
    // Touch input methods called by TouchInputHandler
    // -----------------------------------------------
    public void SwipeRight()
    {
        if (currentLane < 2)
        {
            currentLane++;
            Debug.Log("Swipe right - lane: " + currentLane);
        }
    }

    public void SwipeLeft()
    {
        if (currentLane > 0)
        {
            currentLane--;
            Debug.Log("Swipe left - lane: " + currentLane);
        }
    }

    public void SwipeUp()
    {
        if (isGrounded)
        {
            verticalVelocity = jumpForce;
            Debug.Log("Swipe up - jump!");
        }
    }

    public void SwipeDown()
    {
        if (!isSliding && isGrounded)
        {
            isSliding = true;
            slideStartTime = Time.time;
            Debug.Log("Swipe down - slide!");
        }
    }

    void TakeHit()
    {
        if (isInvincible) return;

        currentLives--;
        Debug.Log("Hit! Lives remaining: " + currentLives);

        ApplyKnockback();

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            isInvincible = true;
            invincibilityStartTime = Time.time;
            Debug.Log("Invincibility started at: " + Time.time);
        }
    }

    public void Die()
    {
        isAlive = false;
        Debug.Log("Die() called!");

        GameManager gm = gameManager;
        if (gm != null)
        {
            Debug.Log("GameManager found, calling OnPlayerDeath");
            gameManager.OnPlayerDeath();
        }
        else
        {
            Debug.Log("GameManager is NULL in PlayerController!");
        }
    }

    public void SetVerticalVelocity(float verticalVelocity){
        this.verticalVelocity = verticalVelocity;
    }

    public void SetIsGrappling(bool value){
        this.isGrappling = value;
    }

    // Getters for UI
    public int GetLives() { return currentLives; }
    public bool GetInvincible() { return isInvincible; }
    public float GetJumpForce() { return jumpForce; }
    public float GetGravity() { return gravity; }
    public bool GetIsGrounded(){ return isGrounded; }
    public bool GetIsGrappling() { return isGrappling; }
}