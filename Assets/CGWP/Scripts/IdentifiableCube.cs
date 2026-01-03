using UnityEngine;

public class IdentifiableCube : MonoBehaviour
{
    public int cubeNumber;

    

    public void OnSelect()
    {
        Color cubeColor = MemoryGameManager.Instance.getColor(cubeNumber);

        Debug.Log("Selected cube: " + cubeNumber + " with color: " + cubeColor);
        GameObject cubeFiller = gameObject.transform.Find("CubeFiller").gameObject;
        cubeFiller.GetComponent<Renderer>().material.color = cubeColor;
        
        //cubeFiller.SetActive(!cubeFiller.activeSelf);
    }
}
