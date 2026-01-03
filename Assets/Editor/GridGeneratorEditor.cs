using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GridGenerator))]
public class GridGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        GridGenerator gridGenerator = (GridGenerator)target;

        EditorGUI.BeginChangeCheck();  // Track changes

        int newGridSize = EditorGUILayout.IntField("Grid Size", gridGenerator.gridSize);
        float newCellSize = EditorGUILayout.FloatField("Cell Size", gridGenerator.cellSize);
                // Add a field for assigning the prefab
        GameObject cubePrefab = (GameObject)EditorGUILayout.ObjectField("Cube Prefab", gridGenerator.cubePrefab, typeof(GameObject), false);


        if (EditorGUI.EndChangeCheck())  // Check for changes
        {
            Undo.RecordObject(gridGenerator, "Grid Change");
            gridGenerator.gridSize = newGridSize;
            gridGenerator.cellSize = newCellSize;
            gridGenerator.cubePrefab = cubePrefab;
            gridGenerator.GenerateGrid();
        }

        if (GUILayout.Button("Regenerate Grid"))
        {
            gridGenerator.GenerateGrid();
        }

        if (GUILayout.Button("Clear Grid"))
        {
            gridGenerator.ClearGrid();
        }
    }
}