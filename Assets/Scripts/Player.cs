using UnityEngine;

public class Player : MonoBehaviour
{
    // Array of sprites used to animate the player (like flapping wings)
    public Sprite[] sprites;

    // Upward force applied when the player "jumps"
    public float strength = 5f;

    // Gravity force pulling the player down
    public float gravity = -9.81f;

    // Factor to tilt the player based on movement direction
    public float tilt = 5f;

    // Reference to the SpriteRenderer component to change the sprite
    private SpriteRenderer spriteRenderer;

    // Current movement direction (velocity) of the player
    private Vector3 direction;

    // Index to track which sprite is currently displayed
    private int spriteIndex;

    private void Awake()
    {
        // Get the SpriteRenderer component attached to this GameObject
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Repeatedly call AnimateSprite every 0.15 seconds to cycle through sprites
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        // Reset player position to y = 0 when enabled (e.g., game restart)
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;

        // Reset movement direction
        direction = Vector3.zero;
    }

    private void Update()
    {
        // Check for input: Space key or left mouse click
        // Apply upward force when pressed
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) {
            direction = Vector3.up * strength;
        }

        // Apply gravity to the player's vertical direction
        direction.y += gravity * Time.deltaTime;

        // Update the player's position based on direction
        transform.position += direction * Time.deltaTime;

        // Tilt the player based on vertical velocity (upward tilt when moving up, downward when falling)
        Vector3 rotation = transform.eulerAngles;
        rotation.z = direction.y * tilt;
        transform.eulerAngles = rotation;
    }

    private void AnimateSprite()
    {
        // Move to the next sprite in the array
        spriteIndex++;

        // Loop back to the first sprite if we reach the end
        if (spriteIndex >= sprites.Length) {
            spriteIndex = 0;
        }

        // Update the spriteRenderer with the current sprite
        if (spriteIndex < sprites.Length && spriteIndex >= 0) {
            spriteRenderer.sprite = sprites[spriteIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If the player collides with an obstacle, trigger Game Over
        if (other.gameObject.CompareTag("Obstacle")) {
            GameManager.Instance.GameOver();
        }
        // If the player passes through a scoring zone, increase score
        else if (other.gameObject.CompareTag("Scoring")) {
            GameManager.Instance.IncreaseScore();
        }
    }
}