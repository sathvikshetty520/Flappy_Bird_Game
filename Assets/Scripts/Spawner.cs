using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Prefab reference for the Pipes object that will be spawned
    public Pipes prefab;

    // How often pipes should spawn (in seconds)
    public float spawnRate = 1f;

    // Minimum vertical offset for pipe spawning
    public float minHeight = -1f;

    // Maximum vertical offset for pipe spawning
    public float maxHeight = 2f;

    // Vertical gap between the top and bottom pipes
    public float verticalGap = 3f;

    private void OnEnable()
    {
        // Start repeatedly calling the Spawn method at the given spawnRate
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        // Stop spawning pipes when this object is disabled
        CancelInvoke(nameof(Spawn));
    }

    private void Spawn()
    {
        // Create a new Pipes instance at the spawner's position with no rotation
        Pipes pipes = Instantiate(prefab, transform.position, Quaternion.identity);

        // Randomly adjust the vertical position of the pipes within the min/max range
        pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);

        // Set the vertical gap between the pipes
        pipes.gap = verticalGap;
    }
}
