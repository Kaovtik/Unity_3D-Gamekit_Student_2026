using Gamekit3D;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    public string characterName = "Ellen";
    public int numberOfGames;
    public bool zombie;
    
    void Awake()
    {
        if (zombie == true)
            numberOfGames = 3;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
