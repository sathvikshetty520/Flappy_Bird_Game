using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(-1)] // Ensures GameManager runs before other scripts
public class GameManager : MonoBehaviour
{
    // Singleton instance of GameManager (only one allowed in the scene)
    public static GameManager Instance { get; private set; }

    // References to other game objects and UI elements
    [SerializeField] private Player player;       // Player script reference
    [SerializeField] private Spawner spawner;     // Spawner script reference
    [SerializeField] private TMP_Text scoreText;  // TextMeshPro UI element for score display
    [SerializeField] private GameObject playButton; // Play button UI
    [SerializeField] private GameObject gameOver;   // Game Over UI panel

    // Current score (read-only outside this class)
    public int score { get; private set; } = 0;

    private void Awake()
    {
        // Implement Singleton pattern: only one GameManager should exist
        if (Instance != null) {
            DestroyImmediate(gameObject); // Destroy duplicate GameManager
        } else {
            Instance = this; // Assign this as the active instance
        }
    }

    private void OnDestroy()
    {
        // Clear the instance when this GameManager is destroyed
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        // Pause the game at the start (waiting for player to press Play)
        Pause();
    }

    public void Pause()
    {
        // Stop game time and disable player controls
        Time.timeScale = 0f;
        player.enabled = false;
    }

    public void Play()
    {
        // Reset score and update UI
        score = 0;
        scoreText.text = score.ToString();

        // Hide Play and Game Over UI panels
        playButton.SetActive(false);
        gameOver.SetActive(false);

        // Resume game time and enable player controls
        Time.timeScale = 1f;
        player.enabled = true;

        // Find all existing pipes in the scene and destroy them (reset environment)
        Pipes[] pipes = Object.FindObjectsByType<Pipes>(FindObjectsSortMode.None);

        for (int i = 0; i < pipes.Length; i++) {
            Destroy(pipes[i].gameObject);
        }
    }

    public void GameOver()
    {
        // Show Play button and Game Over UI
        playButton.SetActive(true);
        gameOver.SetActive(true);

        // Pause the game
        Pause();
    }

    public void IncreaseScore()
    {
        // Increase score and update UI text
        score++;
        scoreText.text = score.ToString();
    }
}