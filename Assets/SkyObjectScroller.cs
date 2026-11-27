using UnityEngine;

public class SkyObjectScroller : MonoBehaviour
{
    [Header("Scroll Settings")]
    public float speedMultiplier = 0.5f; // Use the exact same value on all sky objects to prevent drift
    public float loopWidth = 22f;        // Total horizontal distance before wrapping back to the right

    [Header("Optional Random Y on Respawn")]
    public bool randomizeHeight = false;
    public float minY = 1.5f;
    public float maxY = 4.0f;

    private float leftExitX;

    void Start()
    {
        float halfCameraWidth = Camera.main.orthographicSize * Camera.main.aspect;
        leftExitX = Camera.main.transform.position.x - halfCameraWidth - 2f;
    }

    void Update()
    {
        if (GameManager.instance == null) return;

        float speed = GameManager.instance.gameSpeed * speedMultiplier;
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x <= leftExitX)
        {
            float newY = randomizeHeight ? Random.Range(minY, maxY) : transform.position.y;
            // Adding loopWidth preserves exact relative spacing between all sky objects
            transform.position = new Vector3(transform.position.x + loopWidth, newY, transform.position.z);
        }
    }
}