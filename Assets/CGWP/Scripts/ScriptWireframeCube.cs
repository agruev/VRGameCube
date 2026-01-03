using UnityEngine;
using UnityEditor;

public class ScriptWireframeCube : MonoBehaviour
{
    public float size = 1f;  // Cube size
    public GameObject cubeLinePrefab;  // Assign a thin cube prefab

    void Start()
    {
    }

    public void GenerateWireframe()
    {

        ClearGrid();
        float halfSize = size / 2f;

        // Define cube corners
        Vector3[] vertices = {
            new Vector3(-halfSize, -halfSize, -halfSize),  // 0
            new Vector3(halfSize, -halfSize, -halfSize),   // 1
            new Vector3(halfSize, halfSize, -halfSize),    // 2
            new Vector3(-halfSize, halfSize, -halfSize),   // 3
            new Vector3(-halfSize, -halfSize, halfSize),   // 4
            new Vector3(halfSize, -halfSize, halfSize),    // 5
            new Vector3(halfSize, halfSize, halfSize),     // 6
            new Vector3(-halfSize, halfSize, halfSize)     // 7
        };

        // Define edges (pairs of vertices)
        int[,] edges = {
            { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 0 }, // Front face edges
            { 4, 5 }, { 5, 6 }, { 6, 7 }, { 7, 4 }, // Back face edges
            { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 }  // Connecting edges
        };

        // Instantiate a cube-based line for each edge
        for (int i = 0; i < edges.GetLength(0); i++)
        {
            Vector3 start = vertices[edges[i, 0]];
            Vector3 end = vertices[edges[i, 1]];
            CreateLine(start, end);
        }
    }

    void CreateLine(Vector3 start, Vector3 end)
    {
        // Create a thin cube to represent a line
        GameObject line = (GameObject)PrefabUtility.InstantiatePrefab(cubeLinePrefab, transform);
        Vector3 midPoint = (start + end) / 2f;
        line.transform.localPosition = midPoint;

        // Set line scale based on distance
        Vector3 direction = end - start;
        line.transform.right = direction.normalized;
        line.transform.localScale = new Vector3(direction.magnitude, 0.05f, 0.05f);
    }

    public void ClearGrid()
    {
       while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }
}
