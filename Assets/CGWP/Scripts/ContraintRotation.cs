using UnityEngine;

public class ConstrainRotation : MonoBehaviour
{
    public Vector3 allowedAxis = Vector3.up; // Only allow Y-axis rotation
    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Get current rotation delta from initial
        Quaternion currentRotation = transform.rotation;
        Vector3 euler = (currentRotation * Quaternion.Inverse(initialRotation)).eulerAngles;

        // Constrain rotation to allowed axis (e.g., Y only)
        float yRotation = euler.y;
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f) * initialRotation;
    }
}
