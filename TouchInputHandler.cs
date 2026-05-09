using UnityEngine;

public class TouchInputHandler : MonoBehaviour
{
    [Header("Swipe Settings")]
    public float swipeThreshold = 50f;    // minimum pixels for a swipe
    public float swipeTimeLimit = 0.3f;   // max seconds for a swipe

    private Vector2 touchStartPos;
    private float touchStartTime;
    private PlayerController playerController;
    private bool touchActive = false;

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);

        switch (touch.phase)
        {
            case TouchPhase.Began:
                touchStartPos = touch.position;
                touchStartTime = Time.time;
                touchActive = true;
                break;

            case TouchPhase.Ended:
                if (!touchActive) break;
                touchActive = false;
                ProcessSwipe(touch.position);
                break;

            case TouchPhase.Canceled:
                touchActive = false;
                break;
        }
    }

    void ProcessSwipe(Vector2 endPos)
    {
        float swipeTime = Time.time - touchStartTime;

        // Too slow to be a swipe — ignore
        if (swipeTime > swipeTimeLimit) return;

        Vector2 delta = endPos - touchStartPos;
        float absX = Mathf.Abs(delta.x);
        float absY = Mathf.Abs(delta.y);

        // Must exceed threshold to count as swipe
        if (absX < swipeThreshold && absY < swipeThreshold) return;

        if (playerController == null) return;

        if (absX > absY)
        {
            // Horizontal swipe
            if (delta.x > 0)
                playerController.SwipeRight();
            else
                playerController.SwipeLeft();
        }
        else
        {
            // Vertical swipe
            if (delta.y > 0)
                playerController.SwipeUp();
            else
                playerController.SwipeDown();
        }
    }
}