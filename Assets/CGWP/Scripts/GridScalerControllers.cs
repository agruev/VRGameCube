using UnityEngine;

public class GridScalerControllers : MonoBehaviour
{
    public float scaleSpeed = 0.5f;     // Units per second
    public float minScale = 0.1f;
    public float maxScale = 3.0f;

    private void Update()
    {
        Vector3 scaleChange = Vector3.zero;


        // A button: scale up
        if (OVRInput.Get(OVRInput.Button.One)) // 'A' on right controller
        {
            scaleChange = Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // B button: scale down
        if (OVRInput.Get(OVRInput.Button.Two)) // 'B' on right controller
        {
            scaleChange = -Vector3.one * scaleSpeed * Time.deltaTime;
        }

        // Apply new scale and clamp it
        Vector3 newScale = transform.localScale + scaleChange;
        float clampedX = Mathf.Clamp(newScale.x, minScale, maxScale);
        transform.localScale = new Vector3(clampedX, clampedX, clampedX);
    }
}
