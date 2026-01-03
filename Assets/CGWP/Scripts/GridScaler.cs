using UnityEngine;

public class GridScaler : MonoBehaviour
{
    public float scaleSpeed = 0.1f; // Adjust scaling speed
    private float targetScale = 1f; // Default scale

    void Update()
    {
        if (!Application.isFocused) return; // Ensures Unity app is focused

        float scaleAmount = 0f;

        // Detect key presses only when first pressed, not held
        if (Input.GetKey(KeyCode.UpArrow))
        {
            scaleAmount = 1f; 
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            scaleAmount = -1f;
        }

        if (scaleAmount != 0f)
        {
            targetScale += scaleAmount * scaleSpeed;
            targetScale = Mathf.Clamp(targetScale, 0.05f, 10f); // Limit scaling

            transform.localScale = Vector3.one * targetScale;
        }
    }
}
