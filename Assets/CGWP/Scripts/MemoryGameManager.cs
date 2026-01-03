using UnityEngine;
using System.Collections.Generic;

public class MemoryGameManager : MonoBehaviour
{
    
    public int cubesCount = 8;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    List<Color> colors;
    
    // Singleton instance
    public static MemoryGameManager Instance { get; private set; }

    private void Awake()
    {
        // Setup the singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }
    void Start()
    {
        initializeGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void initializeGame()
    {
        initColors();
        createColorMap();
        // Print the color map for debugging
        foreach(KeyValuePair<int, Color> pair in colorMap)
        {
            Debug.Log($"Cube {pair.Key}: Color = {pair.Value}");
        }

    }

    Dictionary<int, Color> colorMap = new Dictionary<int, Color>();
    void createColorMap()
    {
        // Create a temporary list to track available colors
        List<Color> availableColors = new List<Color>();
        
        // Add each color twice since we need pairs
        foreach(Color color in colors)
        {
            availableColors.Add(color);
            availableColors.Add(color);
        }

        // Assign random colors to numbers 1-8
        System.Random rnd = new System.Random();
        for(int i = 1; i <= cubesCount; i++)
        {
            // Get random index from remaining colors
            int randomIndex = rnd.Next(0, availableColors.Count);
            
            // Assign the color to the number in our map
            colorMap.Add(i, availableColors[randomIndex]);
            
            // Remove the used color from available colors
            availableColors.RemoveAt(randomIndex);
        }
    }

    public Color getColor(int cubeNumber)
    {
        return colorMap[cubeNumber];
    }
    void initColors()
    {
        // Create a list of colors        
        colors = new List<Color>();
        colors.Add(Color.red);
        colors.Add(Color.blue);
        colors.Add(Color.yellow);
        colors.Add(Color.green);
        // colors.Add(Color.purple);
        // colors.Add(Color.orange);
        // colors.Add(Color.pink);
        // colors.Add(Color.gray);
        // colors.Add(Color.cyan);
        
    }
}
