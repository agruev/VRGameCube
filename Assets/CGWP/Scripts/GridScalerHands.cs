using UnityEngine;

public class GridScalerHands : MonoBehaviour
{
    public OVRHand leftHand;
    public OVRHand rightHand;

    private Vector3 initialScale;
    private float initialHandDistance;
    private bool isScaling = false;
    

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (leftHand.IsTracked && rightHand.IsTracked)
        {
            Vector3 leftHandPosition = leftHand.transform.position;
            Vector3 rightHandPosition = rightHand.transform.position;
            float currentHandDistance = Vector3.Distance(leftHandPosition, rightHandPosition);

            if (leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index) && rightHand.GetFingerIsPinching(OVRHand.HandFinger.Index))
            {
                if (!isScaling)
                {
                    // Start scaling
                    isScaling = true;
                    initialHandDistance = currentHandDistance;
                }
                else
                {
                    // Update scale
                    float scaleRatio = currentHandDistance / initialHandDistance;
                    transform.localScale = initialScale * scaleRatio;
                }
            }
            else if (isScaling)
            {
                // Stop scaling
                initialScale = transform.localScale;
                isScaling = false;
            }
        }
    }
}
