using UnityEngine;
using UnityEditor;

public class GridGenerator : MonoBehaviour
{
    
    public int gridSize = 10;

    public float cellSize = 1.0f;
    public GameObject cubePrefab;  // Assign the cube prefab in the inspector


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ClearGrid()
    {
        // Destroy previous grid to prevent duplication if the grid is regenerated
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }


    public void GenerateGrid()
    {
        // Destroy previous grid to prevent duplication if the grid is regenerated
       ClearGrid();

       Debug.Log("Generating grid with Size: " + gridSize);

        // Generate the grid
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                for (int z = 0; z < gridSize; z++)
                {
                    Vector3 position = new Vector3(x * cellSize, y * cellSize, z * cellSize);
                    GameObject cube = (GameObject)PrefabUtility.InstantiatePrefab(cubePrefab, this.transform);
                    cube.transform.localPosition = position;
                    cube.GetComponent<IdentifiableCube>().cubeNumber = x + y * gridSize + z * gridSize * gridSize + 1;
                    Debug.Log("Creating cube for "+position+" with number "+cube.GetComponent<IdentifiableCube>().cubeNumber);
                }
            }
        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
