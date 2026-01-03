using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ScriptWireframeCube))]
public class ScriptWireframeCubeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ScriptWireframeCube scriptWireframeCube = (ScriptWireframeCube)target;

        EditorGUI.BeginChangeCheck();  // Track changes

        float newSize = EditorGUILayout.FloatField("Grid Size", scriptWireframeCube.size);
        
                // Add a field for assigning the prefab
        GameObject newCubeLinePrefab = (GameObject)EditorGUILayout.ObjectField("Cube Line Prefab", scriptWireframeCube.cubeLinePrefab, typeof(GameObject), false);


        if (EditorGUI.EndChangeCheck())  // Check for changes
        {
            Undo.RecordObject(scriptWireframeCube, "Grid Change");
            scriptWireframeCube.size = newSize;
            scriptWireframeCube.cubeLinePrefab = newCubeLinePrefab;
            scriptWireframeCube.GenerateWireframe();
        }

        if (GUILayout.Button("Regenerate Grid"))
        {
            scriptWireframeCube.GenerateWireframe();
        }
    }
}