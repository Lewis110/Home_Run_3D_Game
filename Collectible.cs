using UnityEngine;

public class Collectible : MonoBehaviour
{
    public PowerUpManager.PowerUpType powerUpType;
    public float rotateSpeed = 90f;

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        GameObject hitObject = other.gameObject;

        if (hitObject.CompareTag("Player") ||
            (hitObject.transform.parent != null &&
             hitObject.transform.parent.CompareTag("Player")))
        {
            PowerUpManager powerUpManager =
                hitObject.GetComponentInParent<PowerUpManager>();

            if (powerUpManager != null)
            {
                powerUpManager.ActivatePowerUp(powerUpType);
            }
            else
            {
                Debug.Log("PowerUpManager not found!");
            }

            Destroy(gameObject);
        }
    }
}