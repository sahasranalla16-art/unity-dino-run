using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public float gameSpeed = 8f;
    public float maxGameSpeed = 18f;
    public float speedIncreaseRate = 0.2f;

    public TextMeshProUGUI scoreText;
    public GameObject gameOverUI;

    [Header("500-Point Milestone & Theme Toggle")]
    public int milestoneInterval = 500;
    public Camera mainCamera;
    public Color darkModeColor = new Color(0.22f, 0.21f, 0.20f);  // Your current dark slate
    public Color lightModeColor = new Color(0.96f, 0.96f, 0.96f); // Off-white day mode
    public Color lightTextColor = new Color(0.86f, 0.86f, 0.86f); // Text color during dark mode
    public Color darkTextColor = new Color(0.25f, 0.25f, 0.25f);  // Text color during light mode
    public float colorTransitionSpeed = 3f;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip milestoneSound; // Plays every 500 points
    public AudioClip gameOverSound;  // Optional: plays on collision

    private float score;
    private int lastMilestoneStep = 0;
    private bool isDarkMode = true; // Starts in your current dark theme
    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        if (mainCamera == null) mainCamera = Camera.main;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        // Increase speed up to cap and accumulate score
        gameSpeed = Mathf.Min(gameSpeed + speedIncreaseRate * Time.deltaTime, maxGameSpeed);
        score += gameSpeed * Time.deltaTime * 2f;

        int currentScore = Mathf.FloorToInt(score);

        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString("D5");
        }

        CheckMilestone(currentScore);
        UpdateThemeColors();
    }

    void CheckMilestone(int currentScore)
    {
        if (milestoneInterval <= 0) return;

        int currentStep = currentScore / milestoneInterval;

        // Triggers once each time score crosses 500, 1000, 1500, etc.
        if (currentStep > lastMilestoneStep)
        {
            lastMilestoneStep = currentStep;
            isDarkMode = !isDarkMode; // Toggle between dark and light mode

            if (audioSource != null && milestoneSound != null)
            {
                audioSource.PlayOneShot(milestoneSound);
            }
        }
    }

    void UpdateThemeColors()
    {
        if (mainCamera != null)
        {
            Color targetBg = isDarkMode ? darkModeColor : lightModeColor;
            mainCamera.backgroundColor = Color.Lerp(mainCamera.backgroundColor, targetBg, Time.deltaTime * colorTransitionSpeed);
        }

        if (scoreText != null)
        {
            scoreText.color = isDarkMode ? lightTextColor : darkTextColor;
        }
    }

    public void GameOver()
    {
        if (isGameOver) return; // Prevents double-playing the Game Over sound

        isGameOver = true;
        Time.timeScale = 0f;

        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
    }
}