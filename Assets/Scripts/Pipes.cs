using UnityEngine;

public class Pipes : MonoBehaviour
{
    // References to the top and bottom pipe transforms
    public Transform top;
    public Transform bottom;

    // Speed at which the pipes move left across the screen
    public float speed = 5f;

    // Vertical gap between the top and bottom pipes
    public float gap = 3f;

    // Left boundary of the screen (used to destroy pipes once off-screen)
    private float leftEdge;

    private void Start()
    {
        // Calculate the left edge of the screen in world coordinates
        // Subtracting 1f ensures pipes are destroyed slightly off-screen
        leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;

        // Adjust the top pipe upward by half the gap
        top.position += Vector3.up * gap / 2;

        // Adjust the bottom pipe downward by half the gap
        bottom.position += Vector3.down * gap / 2;
    }

    private void Update()
    {
        // Move the pipes left continuously at the given speed
        transform.position += speed * Time.deltaTime * Vector3.left;

        // Destroy the pipes once they move past the left edge of the screen
        if (transform.position.x < leftEdge) {
            Destroy(gameObject);
        }
    }
}
