using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    void Update()
    {
        // Pull the current game speed from the GameManager
        float currentSpeed = GameManager.instance.gameSpeed;
        transform.position += Vector3.left * currentSpeed * Time.deltaTime;

        // Destroy obstacle once it passes far left of the screen
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}