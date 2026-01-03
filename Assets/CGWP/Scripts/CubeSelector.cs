using UnityEngine;

public class CubeSelector : MonoBehaviour
{
    public float maxDistance = 10f;
    public LayerMask cubeLayer;
    public LineRenderer laserPointer; // Optional visual ray

    private Transform selected;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Visual pointer (optional)
        if (laserPointer != null)
        {
            laserPointer.SetPosition(0, ray.origin);
            laserPointer.SetPosition(1, ray.origin + ray.direction * maxDistance);
        }

        if (Physics.Raycast(ray, out hit, maxDistance, cubeLayer))
        {
            // Highlighting or hover logic can go here
            //Debug.Log("Raycast hit: " + hit.collider.gameObject.name);
            if (laserPointer != null)
            {
                laserPointer.SetPosition(1, hit.point);
            }

            if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger) || 
                OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                Debug.Log("PrimaryIndexTrigger");
                var identifiable = hit.collider.GetComponent<IdentifiableCube>();

                if (identifiable != null)
                {
                    identifiable.OnSelect();
                }
            }
        }
    }
}
