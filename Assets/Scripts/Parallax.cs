using UnityEngine;

public class Parallax : MonoBehaviour
{
    // Speed at which the background texture scrolls horizontally
    public float animationSpeed = 1f;

    // Reference to the MeshRenderer component (used to access the material/texture)
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        // Get the MeshRenderer component attached to this GameObject
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        // Continuously move the texture offset to the right over time
        // This creates the illusion of a scrolling background (parallax effect)
        meshRenderer.material.mainTextureOffset += new Vector2(animationSpeed * Time.deltaTime, 0);
    }
}