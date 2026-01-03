using UnityEngine;

public class ScaleAndRotateController : MonoBehaviour
{
    [Header("Scaling Settings")]
    public float scaleSpeed = 0.5f;     // Units per second
    public float minScale = 0.1f;
    public float maxScale = 3.0f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 150f;   // Degrees per second

    void Update()
    {
        HandleScaling();
        HandleRotation();
    }

    void HandleScaling()
    {
        Vector3 scaleChange = Vector3.zero;

        // A button = scale up
        if (OVRInput.Get(OVRInput.Button.One)) // A button (right controller)
        {
            scaleChange = Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // B button = scale down
        if (OVRInput.Get(OVRInput.Button.Two)) // B button (right controller)
        {
            scaleChange = -Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // Apply and clamp scale
        Vector3 newScale = transform.localScale + scaleChange;
        float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
        transform.localScale = new Vector3(clamped, clamped, clamped);
    }

    void HandleRotation()
    {
        float horizontal = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).x;

        Debug.Log("Horizontal: " + horizontal);

        if (Mathf.Abs(horizontal) > 0.1f)
        {
            float yRotation = horizontal * rotationSpeed * Time.deltaTime;
            transform.Rotate(yRotation, 0f, 0f);
        }
    }


}
