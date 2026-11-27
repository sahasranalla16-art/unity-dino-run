using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    private SpriteRenderer sr;
    private float singleTileWidth;
    private Vector3 startPos;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;

        // Exact world width of ONE single tile of your cropped sprite
        singleTileWidth = sr.sprite.bounds.size.x * transform.localScale.x;
    }

    void Update()
    {
        float speed = GameManager.instance.gameSpeed;
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Once the ground has scrolled exactly one tile's width to the left, snap back to startPos
        if (transform.position.x <= startPos.x - singleTileWidth)
        {
            transform.position += Vector3.right * singleTileWidth;
        }
    }
}