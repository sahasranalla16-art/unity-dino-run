using UnityEngine;

public class DinoController : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float jumpForce = 12f;

    [Header("Running Animation")]
    public Sprite[] runSprites;
    public float animationSpeed = 0.2f;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded = true;
    private int currentFrame = 0;
    private float animationTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Jump when pressing Space, Up Arrow, or Left Mouse/Tap while on the ground
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }

        AnimateRun();
    }

    void AnimateRun()
    {
        if (runSprites == null || runSprites.Length == 0 || sr == null) return;

        // Keep the first running frame steady while airborne
        if (!isGrounded)
        {
            sr.sprite = runSprites[0];
            return;
        }

        animationTimer += Time.deltaTime;
        if (animationTimer >= animationSpeed)
        {
            animationTimer = 0f;
            currentFrame = (currentFrame + 1) % runSprites.Length;
            sr.sprite = runSprites[currentFrame];
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
        }
    }
}