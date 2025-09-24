using UnityEngine;

public class ShrinkPlayer : MonoBehaviour
{
    public Vector3 shrinkScale = new Vector3(0.5f, 0.5f, 0.5f); // smaller size
    private Vector3 originalScale;

    void Start()
    {
        // Save original player size
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.X))
        {
            // Shrink while Y is pressed
            transform.localScale = shrinkScale;
        }
        else
        {
            // Reset to normal size
            transform.localScale = originalScale;
        }
    }
}
